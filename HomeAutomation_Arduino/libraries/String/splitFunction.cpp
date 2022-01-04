#include "splitFunction.h"
STRING::STRING(String s)
{
	str=String(s);
}
String *STRING::split(char seperator)
{
	int i=0,j=0;
	while(i<str.length() && str[i]==seperator)
		i++;
	while(i<str.length())
	{
		if(str[i]==seperator)
		{
			j++;
		}
		else
		string[j]+=str[i];
		i++;
	}
	length=j+1;
	return string;
}
String *STRING::getStrings()
{
	return string;
}
int STRING::getLength()
{
	return length;
}
String removeCharFromString(String str1,char x)
{
	int i=0,j=str1.length(),k;
	while(i<j)
	{
		i=(str1[i]==x)?i++:i;
	}
	while(i<j)
	{
		if(str1[i]==x)
		{
			k=i;
			while(k<j-1)
			{
				str1[k]=str1[k+1];
				k++;
			}
			j--;
		}
		i++;
	}
	return str1;
}
String *STRING::removeAllChar(char x)
{
	for(int i=0;i<getLength();i++)
	{
		string[i]=removeCharFromString(string[i],x);
	}
	return string;
}
bool STRING::contain(String string)
{
	int x=string.length();
	String temp="";
	for(int i=0;i<str.length();i++)
	{
		for(int j=i;j<i+x;j++)
			temp+=str[j];
		if(temp==string)
			return true;
		temp="";
	}
	return false;
}
