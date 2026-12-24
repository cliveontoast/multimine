// This is the main DLL file.

#include "stdafx.h"

#include "Structs.h"

#include "DBlock.h"


pants::DBlock::DBlock(bool _depressed){
	depressed = _depressed;
}

pants::DBlock::DBlock(){
	depressed = false;
}

pants::DBlock::~DBlock(){

}
