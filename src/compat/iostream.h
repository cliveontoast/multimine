// Shim: <iostream.h> was removed from MSVC. Map it to the standard header.
#pragma once
#include <iostream>
using std::cout;
using std::cin;
using std::cerr;
using std::endl;
using std::ostream;
using std::istream;
