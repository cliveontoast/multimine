#ifndef _HAVE_LISTENINGCSOCKET_H
#define _HAVE_LISTENINGCSOCKET_H 1

#include "multimine.h"

class ListeningSocket {
public:

	Network* n;
	SOCKET sock;
	struct sockaddr_in address;
	size_t socklen;

//	WSAEVENT socket_event;

	static int normalFlags;

	ListeningSocket(Network* n, int port);

//	~ListeningSocket();

	void Destruct_ListeningSocket();

	void OnAccept();

	void OnClose();

	void Bind(short port);

	void Listen();

	void incomingError(short error,short event);

	void incomingEvent(short event);

	void registerSocket(int wMsg, int flags);
};

#endif /* _HAVE_LISTENINGCSOCKET_H */