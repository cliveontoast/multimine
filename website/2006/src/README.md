# The original PHP website, and how it became HTML

These are the files of the Multimine website, unchanged except for `contact.php`,
where the phone number is replaced by `[phone number removed]`. This README is
new.

## How the PHP site worked

Each page, such as `index.php`, holds only its own text. It includes
`home.php` (where the site's folder is), `functions.php` (the shared layout) and
`global_variables.php`. Then it calls `preSkeleton()`, which prints the page's
header, banner and menu, prints its own text, and calls `postSkeleton()`, which
closes the page. `client_info.php` works out the visitor's browser.

So PHP was only used to put the same frame around every page. Nothing depended on
who was visiting, which is why each page can be saved once as HTML.

## How it was converted

`../build.sh` does this, and its comments have the same numbers:

1. Copy the PHP files to a temporary folder, so these stay as they are.
2. In `functions.php`, change `$client->browser{0}` to `$client->browser[0]`.
   PHP 8 refuses the old way of writing it.
3. Run each of the 11 pages through PHP and save what it prints as a `.html` file.
4. Change Windows line endings to plain ones.
5. Change links between the pages from `.php` to `.html`.
6. Remove the invisible visitor counter, which called counter.digits.com.
7. Copy the style sheet, pictures and downloads that the site needs.
8. Make a stand-in for `multimine.zip`, which is lost.

`mm.opera.css` was meant for the Opera browser, but `functions.php` could not see
the `$client` variable it checks, so every visitor got `mm.css`. The HTML pages
do the same.

## What is left out of this folder

- `yad.menu.php` and `header.php`: parts of another website.
- `before_skeleton.php`: an empty page template that nothing uses.
- `multimineRequestLog.txt`: the visitor log, which has visitors' IP addresses.

`background.gif` and `top.gif` are here although no page uses them.
