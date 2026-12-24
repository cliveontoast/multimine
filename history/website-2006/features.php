<?php

include("home.php");
include("$home/functions.php");
include("$home/global_variables.php");


$keywords = "Multimine - Multiplayer Minesweeper";
$description = "Multimine - Home page of Multiplayer Minesweeper";
$title = "Multimine - Multiplayer Minesweeper";
$file_ = $_SERVER['PHP_SELF'];

preSkeleton($file_, $keywords, $description, $home, $title, $log_file);
?>
<h3>Feature list</h3>
<p>- Fast paced and extremely fun!<br>
  - Looks just like the originally minesweeper, only better.<br>
  - Less bugs than the original minesweeper. In the original minesweeper follow 
  these steps. Press the middle mouse down, press the left mouse down, then move 
  the mouse... seeee!!<br>
  - Playable over a TCP/IP network.<br>
  - Client / Server architecture.<br>
  - Any number of players, limited only by your memory and free sockets.<br>
  - Designed with Microsoft Windows in mind.<br>
  - No need to install it, just download and play*<br>
  - Remembers your player settings and all servers you have joined.<br>
  - Chat with other players on the server.<br>
  - Luigi Easter egg. </p>
<p>* Windows less than XP require additional download.
</p>
<?php
postSkeleton();
?>
