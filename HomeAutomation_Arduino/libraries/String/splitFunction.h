#ifndef splitFunction_h
#define splitFunction_h
#include "Arduino.h"
class STRING
{
	public:
	    STRING(String s);
	    String *split(char seperator);
	    String *getStrings();
	    int getLength();
	    String *removeAllChar(char charToRemove);
	    bool contain(String);
	private :
		String str;
		String string[10];
		int length=0;
};
#endif
