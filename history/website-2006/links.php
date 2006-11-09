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
<h3>Links</h3>
<p>
Check out the <a href="http://www.metanoodle.com/minesweeper/">Authoritative Minesweeper</a>.
</p>
<p>
Talk with other miners at <a href="http://www.planet-minesweeper.com/">Planet Minesweeper</a>.
</p>
<p>
Organise multimine tournaments in the <a href="http://www.planete-demineur.com/phpBB2/viewtopic.php?t=972">First ever multimine tournament</a>
</p>
<p>
Play an alternative multiplayer minesweeper at <a href="http://www.minesweeperlive.com">Minesweeper Live, Multiplayer Minesweeper</a> where you both play to solve the same minefield (but seperately) and race one another.
</p>
<?php
postSkeleton();
/* http://www.wbwip.com/wbw/emailencoder.html */
?>

