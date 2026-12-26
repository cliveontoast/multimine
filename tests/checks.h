/** Small tools for writing tests: TEST names one, CHECK and CHECK_EQUAL say what must be true. */
#ifndef CHECKS_H
#define CHECKS_H

#include <sstream>
#include <string>

typedef void (*TestFunction)();

/** Puts a test on the list that main.cpp works through */
struct TestEntry {
	TestEntry(const char* rule, const char* what, TestFunction run);
};

void checkFailed(const char* file, int line, const std::string& text);
/** How many checks have failed in this test so far */
int failuresInThisTest();

template<class A, class B>
void checkEqual(const char* file, int line, const char* expression, const A& expected, const B& actual){
	if(expected == actual)
		return;
	std::stringstream text;
	text << expression << " should be " << expected << ", but it is " << actual;
	checkFailed(file, line, text.str());
}

/** TEST("SCORE-1", "what the rule says"){ ...checks... } The first part is the rule's id in the rulebook. */
#define TEST(rule, what) TEST_WITH_NUMBER(rule, what, __COUNTER__)
#define TEST_WITH_NUMBER(rule, what, number) TEST_WITH_NAME(rule, what, number)
#define TEST_WITH_NAME(rule, what, number) \
	static void test##number(); \
	static TestEntry entry##number(rule, what, test##number); \
	static void test##number()

#define CHECK(condition) \
	do { if(!(condition)) checkFailed(__FILE__, __LINE__, "This should be true: " #condition); } while(0)
#define CHECK_EQUAL(expected, actual) \
	checkEqual(__FILE__, __LINE__, #actual, expected, actual)

#endif
