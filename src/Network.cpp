#include "multimine.h"
#include "Network.h"

Network::Network(GameController* _gc, bool _client, char* ip, char* port){
	
/* Taken from ms-help://MS.PSDK.1033/winsock/winsock/wsastartup_2.htm
	*/
	WORD wVersionRequested;
	WSADATA wsaData;
	int err;
	
	wVersionRequested = MAKEWORD( 2, 2 );
	
	err = WSAStartup( wVersionRequested, &wsaData );
	if ( err != 0 ) {
		/* Tell the user that we could not find a usable */
		/* WinSock DLL.                                  */
		return;
	}
	
	/* Confirm that the WinSock DLL supports 2.2.*/
	/* Note that if the DLL supports versions greater    */
	/* than 2.2 in addition to 2.2, it will still return */
	/* 2.2 in wVersion since that is the version we      */
	/* requested.                                        */
	
	if ( LOBYTE( wsaData.wVersion ) != LOBYTE(wVersionRequested) ||
		HIBYTE( wsaData.wVersion ) != HIBYTE(wVersionRequested) ) {
		/* Tell the user that we could not find a usable */
		/* WinSock DLL.                                  */
		WSACleanup( );
		return; 
	}
	
	/* The WinSock DLL is acceptable. Proceed. */
	
	isClient = _client;
	gc = _gc;
	if(isClient){
		myConnections = new MMPSocket(this, ip, port);
	}
	
	else{// is server
		myConnections = new MMPSocket[gc->maxPlayers];
		newConnections = new MMPSocket[gc->maxPlayers];
		listener = new ListeningSocket(this, "4987");
		client_count = 0;
	}
	
}

Network::~Network(){
	
	if(isClient){
		delete myConnections;
	}
	else{
		delete[] myConnections;
	}
	WSACleanup();
}



MMPSocket* Network::checkSocket(SOCKET s, UINT NETWORK_MSG){
	MMPSocket* mmps = myConnections;
	if(isClient){
		if(mmps->sock == s){
			return mmps;
		}
		MMPSocket::constructErrorMessage(MMPSocket::se_socket_not_found, NULL, __FILE__, __LINE__, NULL, NULL);
	}
	else {
		int i;
		switch(NETWORK_MSG){
		case SERVER_MMPSOCKET_EVENT:
			for(i=0;i<gc->maxPlayers;i++){
				mmps = &myConnections[i];
				if(mmps->sock == s)
					return mmps;
			}
			break;
		
		case SERVER_TEMPSOCK_EVENT:
			for(i=0;i<gc->maxPlayers;i++){
				mmps = &newConnections[i];
				if(mmps->sock == s)
					return mmps;
			}
			
			break;

		case SERVER_LISTENING_SOCKET_EVENT:
			if(s == listener->sock)
				return myConnections;
		}
	}
	return NULL;
}



Network::incomingError(short error, short event, SOCKET s, UINT NETWORK_MSG){
	MMPSocket* mmps;
	if( (mmps = checkSocket(s, NETWORK_MSG)) == NULL){
		MMPSocket::constructErrorMessage(MMPSocket::se_socket_not_found, NULL, __FILE__, __LINE__, 
			inet_ntoa(mmps->address.sin_addr), ntohs(mmps->address.sin_port));
	}
	if(mmps != NULL){
		switch(event){
		case FD_CONNECT:
			MMPSocket::constructErrorMessage(MMPSocket::se_connection_refused, error, __FILE__, __LINE__, 
				inet_ntoa(mmps->address.sin_addr), ntohs(mmps->address.sin_port));
			
			break;
		
		case FD_READ:
		case FD_WRITE:
		case FD_OOB:
		case FD_ACCEPT:
		case FD_CLOSE:
		case FD_QOS:
		case FD_GROUP_QOS:
		case FD_ROUTING_INTERFACE_CHANGE:
		case FD_ADDRESS_LIST_CHANGE:
		default:
			MMPSocket::constructErrorMessage(MMPSocket::se_unknown_error, error, __FILE__, __LINE__, 
				inet_ntoa(mmps->address.sin_addr), ntohs(mmps->address.sin_port));
		}
	}

}

Network::incomingEvent(short event, SOCKET s, UINT NETWORK_MSG){
	MMPSocket* mmps;
	if((mmps = checkSocket(s, NETWORK_MSG)) == NULL){
		MMPSocket::constructErrorMessage(MMPSocket::se_socket_not_found, NULL, __FILE__, __LINE__, NULL, NULL);
	}
	switch(NETWORK_MSG){
	case CLIENT_MMPSOCKET_EVENT:
	case SERVER_MMPSOCKET_EVENT:
	case SERVER_TEMPSOCK_EVENT:
		switch(event){
		case FD_READ:
			mmps->OnReceive();
			break;
			
		case FD_WRITE:
			mmps->OnSend();
			break;
			
		case FD_OOB:
			mmps->OnOutOfBandData();
			break;
			
		case FD_ACCEPT:
			mmps->OnAccept();
			break;
			
		case FD_CONNECT:
			mmps->OnConnect();
			
			break;
			
		case FD_CLOSE:
			mmps->OnClose();
			break;

		default:
			MMPSocket::constructErrorMessage(MMPSocket::se_reached_unallowed_default_case, NULL, __FILE__, __LINE__, 
				inet_ntoa(mmps->address.sin_addr), ntohs(mmps->address.sin_port));
		}
		break;

	case SERVER_LISTENING_SOCKET_EVENT:

		switch(event){
		case FD_ACCEPT:
			listener->OnAccept();	
			break;
		case FD_CLOSE:
			listener->OnClose();
			break;
	
		default:
			MMPSocket::constructErrorMessage(MMPSocket::se_reached_unallowed_default_case, NULL, __FILE__, __LINE__, 
				inet_ntoa(mmps->address.sin_addr), ntohs(mmps->address.sin_port));
		}
		break;

	default:
		MMPSocket::constructErrorMessage(MMPSocket::se_reached_unallowed_default_case, NULL, __FILE__, __LINE__, 
			inet_ntoa(mmps->address.sin_addr), ntohs(mmps->address.sin_port));
		break;
	}
}



Network::addMMPSocket(SOCKET s, sockaddr_in sockAddr, int adLen){
	if(!isClient){
		
		if(client_count < gc->maxPlayers){
			for(int i=0;i<gc->maxPlayers;i++){
				if( newConnections[i].n == NULL){
					newConnections[i].Attach(s, sockAddr, adLen);
					newConnections[i].Construct(this, -i-1);
					newConnections[i].registerSocket(SERVER_TEMPSOCK_EVENT, NULL);
					break;
				}
			}
			newConnections[i].queueMessage(mmp_server_request_client_data, NULL);
		}
		else {
			// untested
			for(int i=0;i<gc->maxPlayers;i++){
				if( newConnections[i].n == NULL){
					newConnections[i].queueMessage(mmp_server_deny_new_client, NULL);
					newConnections[i].Detach(SD_RECEIVE);
				}
			}
			
		}	
	}
}
  
Network::closeSocket(int player){
	if(isClient){
		// i'm sure this will be 100% 0  :)
		if(player = 0){
			// send the gc saying your connection is lost.. which is very bad!	
	//		myConnections->Close();
		}
	}
	else {
	//	myConnections[player]->close;
	//	myConnections[player]->n = NULL;
	}
}
					
				
Network::processPendingMessage(mmpMSG head, int player){
	MMPSocket* mmps;
	if(isClient){
		mmps = myConnections;	
	}
	else {
		if(player > 0){
			mmps = &myConnections[player];
		}
		else if (player < 0){
			mmps = &newConnections[-(player+1)];
		}
	}

	if(isClient){
		switch(head.mmpHead){
		case mmp_server_request_client_data:
			mmpMSG_client_request_data reply;
			
			reply.colour = gc->players[0].colour->ToCOLORREF();
			memcpy(reply.name, gc->players[0].name, NAME_MAX);
			
			mmps->queueMessage(mmp_client_reply_client_data, &reply);
			break;
		}
	}
	else {
		switch(head.mmpHead){
		case mmp_client_reply_client_data:
			int f = 5;
			break;
		}
	}
}

// if its zero, send to all connections
/*
Network::sendMessage(MMP* head, char* data, short player){
	myConnections[i].appendMessage(data, sizeof(MMP));
}
*/

int Network::messageSizes(MMP head){
	switch(head){
	case mmp_server_deny_new_client:						return 0;
	case mmp_server_request_client_data:				return 0;
	case mmp_client_reply_client_data:						return sizeof(mmpMSG_client_request_data);
	case mmp_server_accept_new_client:					return 0;
	case mmp_server_broadcast_new_client:					return 0;
	case mmp_client_change_player_properties:			return 0;
	case mmp_server_deny_change_player_properties:			return 0;
	case mmp_server_accept_change_player_properties:	return 0;
	case mmp_server_broadcast_change_play_properties:		return 0;
	case mmp_client_left_click:							return 0;
	case mmp_server_broadcast_client_left_click:			return 0;
	case mmp_client_right_click:						return 0;
	case mmp_server_broadcast_client_right_click:			return 0;
	case mmp_client_reveal_click:						return 0;
	case mmp_server_broadcast_client_reveal_click:			return 0;
	case mmp_client_start_game:							return 0;
	case mmp_server_broadcast_start_game:					return 0;
	case mmp_server_end_game:							return 0;
	case mmp_client_end_game_early:							return 0;
	case mmp_client_leave_server:						return 0;
	case mmp_server_client_leaving:							return 0;
	case mmp_server_broadcasts_minefield_seed:			return 0;
	case mmp_client_returns_minefield_hash:					return 0;
	case mmp_server_accepts_returned_minefield_hash:	return 0;
	case mmp_server_rejects_returned_minefield_hash:		return 0;
	case mmp_server_resend_minefield_seed:				return 0;
	case mmp_client_verify_minefield_seed:					return 0;
	case mmp_client_send_chat_text:						return 0;
	case mmp_server_broadcasts_chat_text:					return 0;
	case mmp_server_received_bad_packet:				return 0;
	
	default:
		MMPSocket::constructErrorMessage(MMPSocket::se_reached_unallowed_default_case, NULL, __FILE__, __LINE__, 
			NULL, NULL);
	}
	return 0;
}
					
