#include "multimine.h"
#include "DigitalDisplay.h"

DigitalDisplay::DigitalDisplay(int _digits_displayed, int _integer){
	digits_displayed = _digits_displayed;
	pinteger = new int;
	*pinteger = _integer;
}

DigitalDisplay::DigitalDisplay(int _digits_displayed, int* integer){
	digits_displayed = _digits_displayed;
	pinteger = integer;
}

int DigitalDisplay::getInt(){
	return *pinteger;
}

int* DigitalDisplay::getPInt(){
	return pinteger;
}

void DigitalDisplay::setInt(int i){
	*pinteger = i;
}

DigitalDisplay::~DigitalDisplay(){
	delete pinteger;	
}