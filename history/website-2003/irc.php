<?php

include("home.php");
include("$home/functions.php");
include("$home/global_variables.php");


$keywords = "homepage";
$description = "Multi-mine on irc";
$title = "Welcome to the home of Multimine";
$file_ = $_SERVER['PHP_SELF'];

preSkeleton($file_, $keywords, $description, $home, $title, $log_file);
?>
<p>
As a way to connect with fellow multiminers, please join the Official (and only)
IRC channel. I'm not really ever there, if you want to play with me, contact me.</p>
<p>
<a href="irc://irc.austnet.org/multimine">#multimine @ irc.austnet.org</a>
</p>
<?php
postSkeleton();
?>