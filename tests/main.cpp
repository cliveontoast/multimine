/** Runs the tests. See README.md for how to build it and what it prints. */
#include "programs.h"
#include "checks.h"
#include "random-games.h"

struct Test {
	string rule, what;
	TestFunction run;
};

// made on first use, because the tests in the other files add themselves before main starts
static vector<Test>& tests(){
	static vector<Test> list;
	return list;
}

TestEntry::TestEntry(const char* rule, const char* what, TestFunction run){
	Test t = {rule, what, run};
	tests().push_back(t);
}

static int failures = 0;
static string running = "starting up";

int failuresInThisTest(){
	return failures;
}

void checkFailed(const char* file, int line, const string& text){
	failures++;
	if(failures <= 10)
		printf("  %s(%d): %s\n", file, line, text.c_str());
	else if(failures == 11)
		printf("  ...and more\n");
}

/** In the order of the rulebook: by section, then by number */
static bool comesFirst(const Test& a, const Test& b){
	static const char* sections[] = {"BOARD", "CLICK", "SCORE", "START", "END", "NET", "UI", "NEW", "BUG"};
	int place[2], number[2];
	const Test* both[2] = {&a, &b};
	for(int i = 0; i < 2; i++){
		size_t dash = both[i]->rule.find('-');
		string section = both[i]->rule.substr(0, dash);
		number[i] = atoi(both[i]->rule.c_str() + dash + 1);
		for(place[i] = 0; place[i] < 9 && section != sections[place[i]]; place[i]++)
			;
	}
	return place[0] != place[1] ? place[0] < place[1] : number[0] < number[1];
}

/** @return true if it passed */
static bool runTest(const string& rule, const string& what, TestFunction run){
	failures = 0;
	running = rule + " " + what;
	closeEverything();
	DeleteFile("Player.nfo");
	DeleteFile("Servers.nfo");
	try {
		run();
		closeEverything();
	}
	catch(Exception e){
		checkFailed(__FILE__, __LINE__, string("The game threw an error: ") + (e.msg ? e.msg : ""));
	}
	printf("%s  %-9s %s\n", failures == 0 ? "ok    " : "FAILED", rule.c_str(), what.c_str());
	fflush(stdout);
	return failures == 0;
}

static LONG WINAPI crashed(EXCEPTION_POINTERS* e){
	printf("CRASHED in %s (error %08lX at %p)\n", running.c_str(), e->ExceptionRecord->ExceptionCode, e->ExceptionRecord->ExceptionAddress);
	fflush(stdout);
	return EXCEPTION_EXECUTE_HANDLER;
}

static void lostError(){
	printf("CRASHED in %s (an error that nothing caught)\n", running.c_str());
	fflush(stdout);
	exit(3);
}

/** games.txt is in the tests folder, and this program is in tests\build\Release */
static string findGames(){
	char path[MAX_PATH];
	GetModuleFileName(NULL, path, MAX_PATH);
	string folder = path;
	for(int up = 0; up < 4; up++){
		size_t slash = folder.find_last_of('\\');
		if(slash == string::npos)
			break;
		folder.erase(slash);
		string file = folder + "\\games.txt";
		if(GetFileAttributes(file.c_str()) != INVALID_FILE_ATTRIBUTES)
			return file;
	}
	return "";
}

/** The game keeps Player.nfo and Servers.nfo in the current folder. The tests must not touch yours. */
static string emptyFolder;

static void useEmptyFolder(){
	char path[MAX_PATH];
	GetTempPath(MAX_PATH, path);
	stringstream name;
	name << path << "multimine-tests-" << GetCurrentProcessId();
	emptyFolder = name.str();
	CreateDirectory(emptyFolder.c_str(), NULL);
	SetCurrentDirectory(emptyFolder.c_str());
}

static void removeFolder(){
	DeleteFile("Player.nfo");
	DeleteFile("Servers.nfo");
	SetCurrentDirectory("..");
	RemoveDirectory(emptyFolder.c_str());
}

static void help(){
	printf("multimine-tests               every test, the saved games, and 6,000 new random games\n"
		"multimine-tests rules         only the tests of single rules\n"
		"multimine-tests rules NEW-8   only the tests of one rule, or one section, like NEW\n"
		"multimine-tests saved         only the games in games.txt\n"
		"multimine-tests random 500    only this many new random games\n"
		"multimine-tests random 500 7  the same, from this starting number instead of a new one\n"
		"multimine-tests write games.txt 6000 7  makes the file of saved games again\n");
}

int main(int count, char** words){
	string what = count > 1 ? words[1] : "all";
	bool all = what == "all";
	if(!all && what != "rules" && what != "saved" && what != "random" && what != "write"){
		help();
		return 2;
	}
	if(what == "write"){
		if(count < 5){
			help();
			return 2;
		}
		return writeGames(words[2], atoi(words[3]), atoi(words[4])) ? 0 : 1;
	}

	SetUnhandledExceptionFilter(crashed);
	set_terminate(lostError);
	GdiplusStartupInput input;
	ULONG_PTR token;
	GdiplusStartup(&token, &input, NULL);
	string games = findGames();
	useEmptyFolder();
	clock_t started = clock();
	int passed = 0, failed = 0;

	if(all || what == "rules"){
		string only = count > 2 ? words[2] : "";
		stable_sort(tests().begin(), tests().end(), comesFirst);
		for(size_t i = 0; i < tests().size(); i++){
			Test& t = tests()[i];
			if(!only.empty() && t.rule != only && t.rule.substr(0, t.rule.find('-')) != only)
				continue;
			(runTest(t.rule, t.what, t.run) ? passed : failed)++;
		}
	}
	if(all || what == "saved"){
		savedGamesFile = games;
		(runTest("games", "The saved random games in games.txt", playSavedGames) ? passed : failed)++;
	}
	if(all || what == "random"){
		randomGames = count > 2 && !all ? atoi(words[2]) : 6000;
		randomSeed = count > 3 ? (unsigned int)atoi(words[3]) : (unsigned int)time(NULL);
		(runTest("games", "New random games, with bots", playRandomGames) ? passed : failed)++;
		(runTest("games", "New random games, with the mouse and the real windows", playRandomGamesOnScreen) ? passed : failed)++;
	}

	printf("\n%d passed, %d failed, in %d seconds\n", passed, failed, (int)((clock() - started) / CLOCKS_PER_SEC));
	removeFolder();
	GdiplusShutdown(token);
	return failed == 0 ? 0 : 1;
}
