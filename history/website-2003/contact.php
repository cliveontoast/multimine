<?php

include("home.php");
include("$home/functions.php");
include("$home/global_variables.php");


$keywords = "contact";
$description = "Multi-mine contact page";
$title = "Welcome to the home of Multi-mine";
$file_ = $_SERVER['PHP_SELF'];

preSkeleton($file_, $keywords, $description, $home, $title, $log_file);
?>
<h3>Contact the Author</h3>
<p>
Feel free to contact the author, Clive Gout via any of the following:
</p>
<p>
Send me a web pager message through <a href="http://web.icq.com/wwp?Uin=20269272">ICQ</a>,
I ignore all regular ICQ messages from contacts not on my list.
</p>
<p>
I'm not sure how you can contact me via MSN, because I ignore all messages from people not on my contact list.
</p>
<p>
Send me an email, <a href="&#109;&#097;&#105;&#108;&#116;&#111;:&#099;&#108;&#105;&#118;&#101;&#064;&#098;&#117;&#114;&#046;&#115;&#116;">&#099;&#108;&#105;&#118;&#101;&#064;&#098;&#117;&#114;&#046;&#115;&#116;</a>.
</p>

<?php
postSkeleton();
?>