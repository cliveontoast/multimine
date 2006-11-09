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
<p>
As a way to connect with fellow multiminers, please join the Official (and only)
IRC channel. I'm not really ever there, if you want to play with me, contact me.</p>
<p>
<a href="irc://irc.initialized.org/minesweeper">#minesweeper @ irc.initialized.org</a>
</p>
<?php
postSkeleton();
?>
