# Multimine documents

| Document | What it is |
|---|---|
| [rulebook.md](rulebook.md) | The rules of the C++ version in `src/`, the bugs still in it, the new ideas, and the decisions made so far. It changes with the code. |
| [multimine-v27](multimine-v27/README.md) | How version 27 (2007) works, in enough detail to write it again without its source. It doesn't change. |
| [web-decisions.md](web-decisions.md) | Decisions, ideas and open questions for a version played in a web browser |

The game's own story, from 2002 on, is in [`history`](../history/README.md).

## Building the C++ version

Open `src/multimine-vs2026.sln` in Visual Studio 2026, or `src/multimine-vs2022.sln` in Visual Studio 2022, and build x86. Both open the same project. The program goes to `src/build/Release` or `src/build/Debug`. It can't be built for x64, because its network messages depend on 32 bit sizes.

The same solution also builds the tests. [tests/README.md](../tests/README.md) says how to run them.
