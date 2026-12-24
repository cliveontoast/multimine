# Multimine on the web: decisions, ideas and open questions

Last updated: 24 Dec 2026

This is the list for the web version, as it stood on 24 December 2026.

## Decided by Clive

| # | Decision | Date |
| --- | --- | --- |
| 1 | One player's browser hosts the game and makes every decision. | 10 Dec |
| 2 | It must never cost money for now. Services that stop at their free limit are fine; services that start charging are not. | 23 Dec |
| 3 | Players connect directly to the host over WebRTC. A server only introduces them, and nothing sits in the middle of a game. | 23 Dec |
| 4 | If a connection is lost, or can't be made, too bad. There is no relay fallback. | 23 Dec |
| 5 | If the host leaves, the game is over. | 23 Dec |
| 6 | Faithful 2003 look. | 23 Dec |
| 7 | No Cosmos DB. | 23 Dec |
| 8 | The code starts in a `web/` folder in the repo. | 23 Dec |
| 10 | Every version 27 feature is kept unless Clive agrees to drop it. | 11 Dec |
| 11 | The game should stay playable even if Clive's website is gone. | 11 Dec |
| 12 | The web version does not need to match version 27's behaviour. Its bugs can be fixed, for example. Decision 10 still holds: features are kept. | 24 Dec |
| 13 | The web version does not need to play against the original version 27 program. | 24 Dec |
| 14 | Players in a game may see each other's IP addresses. | 24 Dec |
| 15 | Build a small connection test page, to try from home, work and a phone hotspot. | 24 Dec |

## Recommended, waiting for Clive

| # | Recommendation | Why |
| --- | --- | --- |
| A | Host the page and the introductions on App Service F1 only, using SignalR's long-polling mode. | It stops with an error at its limit and cannot bill. Long polling uses ordinary web requests, so the 5-WebSocket limit should not apply. To be proven in a test. |
| B | Keep Azure SignalR Service Free as the swap-in if F1 struggles. | Also has no paid overage. It allows 20 connections at once and 20,000 messages a day. |
| C | Do not use Container Apps for now. | It keeps running past the free grant and charges for the extra. |
| D | Write the browser side in TypeScript. The small server can still be .NET. | WebRTC is a browser JavaScript feature. Python and Blazor would both need a JavaScript layer to reach it. |
| E | Support IPv6 and IPv4 together, not IPv6 only. | WebRTC tries both. IPv6 only would shut out anyone whose provider lacks it. |
| F | Offer an invite code players can paste to each other by chat or email. | It needs no introduction server, which serves decision 11. |

## Open questions

- [ ] Language for the browser side (see D). The first browser version is written in TypeScript.
- [ ] Which game modes come first? Decision 10 means all of them in the end.
- [ ] Build a small server program on Clive's PC, with one router port open, before direct play? A yes would change decision 3.

## Facts checked on 23 Dec 2026

### What happens at each free limit

| Service | At the limit | Can it bill? |
| --- | --- | --- |
| [App Service F1](https://learn.microsoft.com/azure/app-service/web-sites-monitor) | Stops and returns an error until the quota resets | No, unless moved to a paid plan |
| [Azure SignalR Service Free](https://github.com/MicrosoftDocs/azure-docs/blob/main/includes/signalr-service-limits.md) | New connections over 20 are [refused](https://learn.microsoft.com/azure/azure-signalr/signalr-howto-troubleshoot-guide); no extra messages allowed | No, unless moved to a paid tier |
| [Container Apps](https://learn.microsoft.com/en-us/azure/container-apps/billing) | Keeps running | **Yes** |
| [Cosmos DB free tier](https://learn.microsoft.com/azure/cosmos-db/free-tier) | Keeps running; use above 1,000 RU/s or 25 GB is billed | **Yes** |

- Pay-as-you-go accounts [have no spending limit](https://learn.microsoft.com/en-us/azure/cost-management-billing/manage/spending-limit), so safety comes from only creating services that cannot bill.
- The 20 SignalR connections include the server's own connections, so fewer than 20 are left for players.

### Direct connections

- IPv6 removes address sharing (NAT), but home routers and mobile networks still have firewalls. WebRTC gets through most of them by having both ends call out at once.
- Both players need IPv6 for it to help. In Nov 2024, [APNIC reported](https://blog.apnic.net/2024/11/21/just-how-widely-adopted-is-ipv6-in-australia/) Telstra, Aussie Broadband, Superloop and Vodafone had it for most customers, but not Optus or TPG.
- A computer on a phone's hotspot can often get its own IPv6 address through the phone ([RFC 7278](https://www.rfc-editor.org/rfc/rfc7278) describes how). It depends on the carrier and phone. Over IPv4 it sits behind two layers of address sharing and is more likely to fail.
- WebRTC needs a public "what is my address" (STUN) server. [Cloudflare's](https://developers.cloudflare.com/realtime/turn/faq/) is free and unlimited, and it carries no game traffic.
- Company networks: a web page needs nothing installed, which avoids the EXE problem. Many company firewalls block direct connections, though, and Python would hit the same block.
- A browser cannot talk to the old v27 program directly, because v27 uses raw TCP. Decision 13 means that is fine.

## Ideas for later

- A stand-alone server program, so games can run without any website.
- A new host taking over when the host leaves.
- A swappable message layer (pub/sub), if the introduction server ever needs to grow.
