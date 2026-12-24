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
<img src="multimine-game1.gif">
<?php
postSkeleton();
?>