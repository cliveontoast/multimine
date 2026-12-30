#!/bin/bash
# Turns the original PHP pages in src/ into the plain web pages in site/.
# Needs bash, php and zip. src/README.md explains each step in words.
set -euo pipefail
export TZ=UTC # so that zip and unzip keep file times unchanged on any computer
here=$(cd "$(dirname "$0")" && pwd)
repo=$(cd "$here/../.." && pwd)
src=$here/src
site=$here/site
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT

# 1. Work on a copy, so that src/ is never changed.
cp "$src"/*.php "$work/"

# 2. PHP 8 no longer accepts $text{0}, so write it as $text[0].
sed -i 's/browser{0}/browser[0]/' "$work/functions.php"

rm -rf "$site"
mkdir -p "$site"

# 3. Run each page through PHP, as the web server did for each visitor, and
#    save the HTML that comes out. The other PHP files are only included by these.
for page in index features howtoplay download irc screenshots history future faq links contact; do
	# 4. Use plain line endings.
	# 5. Point the links between pages at .html instead of .php.
	# 6. Leave out the invisible visitor counter from counter.digits.com.
	(cd "$work" && php -d display_errors=stderr -d error_reporting=E_ERROR "$page.php") |
		tr -d '\r' |
		sed -E 's/href="([a-z]+)\.php"/href="\1.html"/g' |
		sed '/<IMG SRC="http:\/\/counter\.digits\.com/,/>/d' > "$site/$page.html"
done

# 7. Copy the style sheet and pictures that the pages use, and the downloads.
cp "$src"/{mm.css,top.jpg,topbackground.gif,clientArea.gif,multimine-game1.gif} "$site/"
cp -r "$src"/{gdiplus.zip,multimine.v28.zip,older.versions} "$site/"

# 8. Make a stand-in for the lost multimine.zip, from the earliest version 26
#    build that survives.
unzip -q -j "$repo/archives/cpp-v20-v27/multimine.old.versions.zip" \
	'*/multimine.icms.version26.debug.vc98.lib.ws2_32.lib.exe' -d "$work/v26"
mv "$work"/v26/*.exe "$work/v26/multimine.exe"
zip -q -X -j "$site/multimine.zip" "$work/v26/multimine.exe"
