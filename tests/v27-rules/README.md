# Version 27 rule check

Runs test games through the original v27 C++ rule code, without its windows or network. It backs the "Run" entries in the [rules document](../../aidlc/spaces/default/knowledge/aidlc-shared/multimine-v27-rules.md).

Run `build.bat`. It copies the rule files from `src` unchanged, builds them with Visual Studio 2019 Build Tools, and prints the results. `expected.txt` is the output it should give.

A remake can use the same boards and clicks as its own tests.
