# The original Multimine website, late 2006

- `site/` is the website as plain web pages. Open `site/index.html` in any
  browser, or put the contents of `site/` on any web host; it needs no PHP.
- `src/` is the original PHP website the pages are made from. Its
  [README](src/README.md) explains how the PHP was converted to HTML.
- `build.sh` does the conversion. To change `site/`, change `src/` or the script
  and run it again.

The newest page is the links page, of 8 Nov 2006. The date of every original
file is in `history/file-metadata.csv`.

## What differs from the original

- Links between pages end in `.html` instead of `.php`.
- The invisible visitor counter from counter.digits.com is left out.
- The phone number on the contact page is removed.
- **`multimine.zip` is a stand-in.** The download page offers version 26, but
  the original zip is lost. This one holds the earliest version 26 build that
  survives, a debug build of 3 Nov 2006 from
  `archives/cpp-v20-v27/multimine.old.versions.zip`. The page already offered
  version 26 on 28 Oct 2006, so it is not the same file, and any text files that
  came with it are missing.

Otherwise the words are as they were, including the spelling, old contact
details and links to other sites that may be gone.

No page links to `multimine.v28.zip`, `older.versions/multimine27test.zip` or
`older.versions/multimine27test3.zip`. They were on the website, so they are
here at the same addresses.
