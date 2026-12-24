// Structs.h

#pragma once

using namespace System;

#define NAME_MAx 32
#define MULTIPLIER_TEXT_LENGTh 3
#define CHAT_MAx = 100



namespace Structs {

	public class Constants
	{
	public:

		 static const int NAME_MAX = 32;
		 static const int CHAT_MAX = 5;
		 static const int MULTIPLIER_TEXT_LENGTH = 3;
	};

	typedef unsigned long DWORD;
	typedef DWORD COLORREF;

	public struct mmpMSG_server_details {
		char serverTitle[Constants::NAME_MAX];
		char cellMultiplier[Constants::MULTIPLIER_TEXT_LENGTH];
		int port;
		int combo_size;
		int combo_game_type;
		int height;
		int width;
		int mines;
		bool endGame;
		int incorrectFlagPenalty;
		int flaggedCell;
		int previousPlayerFlagPenalty;
		int revealMine;
	};

	public struct mmpMSG_client_reply_client_data {
		COLORREF colour;
		char name[Constants::NAME_MAX];
		int server_hash;
		int version;
	};

	public  struct mmpMSG_client_details {
		COLORREF colour;
		char name[Constants::NAME_MAX];
		short playerNo;
	};

	public  struct mmpMSG_client_change_name {
		char name[Constants::NAME_MAX];
	};

	public  struct mmpMSG_server_broadcast_client_name {
		int player;
		char name[Constants::NAME_MAX];
	};

	public  struct mmpMSG_chat_message {
		int length_of_text;
		int player;
		char text[Constants::CHAT_MAX];
	};


		typedef void* PVOID;
		typedef PVOID HANDLE;
		typedef HANDLE HWND;
		
		typedef HANDLE HDC;

		typedef unsigned int UINT;
		typedef long LONG;

		
		typedef struct _RECT { 
		  LONG left; 
		  LONG top; 
		  LONG right; 
		  LONG bottom; 
		} RECT; 
		

		
		typedef unsigned long DWORD;
		typedef DWORD COLORREF;

		typedef struct tagDRAWITEMSTRUCT {
		   UINT CtlType;
		   UINT CtlID;
		   UINT itemID;
		   UINT itemAction;
		   UINT itemState;
		   HWND hwndItem;
		   HDC hDC;
		   RECT rcItem;
		   DWORD itemData;
		} DRAWITEMSTRUCT;


	
}
