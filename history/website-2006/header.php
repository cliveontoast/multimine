<?php

/*

bugs, i need to exit the php when there's an error!


To use this file correctly, four variables should be defined
$file_			the file that is currently being built.
$keywords		the keywords for the web page for search engins
$description	the description of the web page for the search engins
$home			the location of the root directory of this web page
$title			the title of this web page

if these aren't defined then this html will spit out an error and report it to the user.
They in turn can complain to the maintainer of the web page.
*/

include("client_info.php");

$client = new client_info();
$splitter="¯";

function email_maintainer($file_, $message){
	include("maintainer.php");
	$message = "Hello maintainer, 
	
	You are being sent this email because a php page is having a problem and you are listed as the maintainer.
	
	$message";
	
	mail($maintainer, "BLIA YAD WA Web Problem!", $message,
		 "From: clives_php_scripts@$SERVER_NAME\r\n"
		."Reply-To: clives_php_scripts@$SERVER_NAME\r\n"
		."X-Mailer: PHP/" . phpversion());
?>
<h1>Unfortunately, a problem has been reached</h1>
<p>
<?php echo $message?>
</p><p>
An notice has been sent to the web maintainer about this problem. If this problem remains in a few days, please email 
<a href="mailto:<?php echo "$maintainer"?>"><?php echo "$maintainer"?></a>.
</p>
<?php
                                                                                                 	
}

$file_error = false;
$keywords_error = false;
$description_error = false;
$home_error = false;
$title_error = false;
/*
testing thingo.. everything seems to be in order

$file_ = "place";
$keywords = "me me";
$description = "test";
$home = "me";
$title = "test";
*/

if (empty($file_)) $file_error = true;
if (empty($keywords)) $keywords_error = true;
if (empty($description)) $description_error = true;
if (empty($home)) $home_error = true;
if (empty($title)) $title_error = true;

if ($keywords_error || $description_error ||
	$home_error || $title_error || $file_error){
?>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">
<html>
<head>
<META NAME="keywords" CONTENT="Bad web design">
<META NAME="description" CONTENT="Bad web design">
<META HTTP-EQUIV="Expires" CONTENT="Tue, 20 Aug 1996 14:25:27 GMT">
<meta http-equiv="Content-Type" content="text/html; charset=iso-8859-1">
<title>Bad Web Design</title>
</head>
<body>
This web page hasn't lived up to it's expectations. Please contact 
<a href="mailto:<?php echo "$maintainer\">$maintainer";?>"</a> and send them the following information.
<p>
<?php
$text = "variable has not been set.<br>\n";
if ($file_error) echo "A file somewhere hasn't got its \$file variable set properly all other errors are below<br>";
else echo "$file has the following variables set incorrectly.<br>\n";
if ($keywords_error) echo "The keyword $text";
if ($description_error) echo "The description $text";
if ($home_error) echo "The home $text";
if ($title_error) echo "The title $text";
?>
</p>
</body>
</html>
<?php
}
else {


?>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">
<html>
<head>
<META NAME="keywords" CONTENT="<?php echo $keywords ?> BLIA YAD WA Perth" >
<META NAME="description" CONTENT="<?php echo $description ?> BLIA YAD WA Perth">
<META HTTP-EQUIV="Expires" CONTENT="Tue, 20 Aug 1996 14:25:27 GMT">
<link rel="stylesheet" type="text/css" href="<?php echo $home ?>/yad<?php

/*
this solves the problem where opera makes a crap display of the 0 border tables
so ive made a new css file with this not in it

later on, perhaps add in specific ie and netscape ones accordingly
*/
if($client->browser{0} == 'O')
	echo '.opera';

?>

.css">
<meta http-equiv="Content-Type" content="text/html; charset=iso-8859-1">
<title><?php echo $title ?></title>
</head>
<?php include "log.php";
$web_log = "$home/../web_log.txt";
yad_log($file_, $web_log);

} 
?>