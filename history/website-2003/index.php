<?php

include("home.php");
include("$home/functions.php");
include("$home/global_variables.php");


$keywords = "homepage";
$description = "Multi-mine home page";
$title = "Welcome to the home of Multi-mine";
$file_ = $_SERVER['PHP_SELF'];

preSkeleton($file_, $keywords, $description, $home, $title, $log_file);
?>
<h3>Multi-mine home page</h3>
<p>
Welcome to the home of multimine, the first multiplayer minesweeper game where you can truly battle
against one another to find the ultimate champion of minesweeper.
</p>
<p>
If you have played and enjoyed minesweeper, have friends
who have played and enjoyed minesweeper, then this is the game for you!
</p>
<?php
postSkeleton();
?>