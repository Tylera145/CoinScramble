# CoinScramble

A simple online multiplayer game for up to 15 players. One player hosts while everyone else joins with a 6 digit code. Everyone races to grab as many coins in 60 seconds as possible.

One player clicks host and shares join code
Everyone else enters the code to join
Host starts game
Move with WASD or Arrow keys and grab as many coins as possible within time limit
The results show a rank based on coins grabbed in the end
Host can return to lobby to play again

The host is a player who creates the relay session and shares the code
Starts game and goes to the next one.
Runs the game for everyone else
Decides who picks up the coins and if two players run into the same coin they are not both awarded a point

Clients join the lobby
move their own character with movement keys when round is active
Clients cannot control game start/end or new game

All trafic goes through the Relay
Every player signs in with Unity Authentication
Host uses JoinAllocationAsync(14) and then includes host and distributes code
Cleint uses JoinAllocationAsync(joinCode) with entered code
Both go through RelayServerData to Unity Transport

There is no host migrations
So if host leaves the game ends



