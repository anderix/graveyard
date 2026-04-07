/*
Copyright (C) 2008 by Anderix. Written by David M. Anderson. All rights reserved.

This software is provided AS-IS, WITHOUT ANY EXPRESS OR IMPLIED WARRANTY. In no 
event will the author be held liable for any damages arising from the use of this 
software, or from the inability of anyone to use this software.

Permission is granted to anyone to use this software for any purpose, including 
commercial applications, and to alter it and redistribute it freely, subject to 
the following restrictions:  

1. The origin of this software must not be misrepresented; you must not claim 
   that you wrote the original software. 
   
   If you use this software in a product, an acknowledgment in the product 
   documentation would be appreciated but is not required.

2. Altered versions must be plainly marked as such, and must not be 
   misrepresented as being the original software.

3. This notice may not be removed or altered from any distribution.
 */

 
import std.stdio;
import std.file;
import std.regexp;
import std.string;

int main(string[] args) {
	try {
		if ( args.length < 2 || args[1] == "-?" || args[1] == "/?" ) { 
			writeHelp(); 
			return 0; 
		}
		string attributes = null;
		if ( args.length > 4 ) {
			attributes = args[4];
		}
		auto contents = cast(string)read(args[1]);
		string value = sub(contents, args[2], args[3], attributes);
		std.file.write(args[1], value);
		return 0;
	} catch(Exception ex) {
		if ( startsWith(ex.msg, "ArrayBoundsError") ) {
			writefln("Error: Incorrect parameters.");
		} else {
			writefln("Error: " ~ ex.msg);
		}
		writeHelp();
		return 1;
	}
}

void writeHelp() {
	writefln("\nAnderix Text Replacement");
	writefln("Copyright (c) 2008 by Anderix. Written by David M. Anderson. All rights reserved.");
	writefln("\n    Syntax: TXTREPL file regex replacement [attributes]");
	writefln("\nDescription: Replaces text within a file based on a regular expression.");
	writefln("\nParameters:");
	writefln("    file\t\tName of file containing text. Include path if not in current directory.");
	writefln("    regex\t\tRegular expression matching text to replace.");
	writefln("    replacement\t\tText used to replace what is matched by regex.");
	writefln("    attributes\t\tOptional regular expression attributes. Choices are:");
	writefln("\t\t\tg  = global; replace all matches in file.");
	writefln("\t\t\ti  = case insensitive.");
	writefln("\t\t\tgi = global and case insensitive.");
	writefln("\nUse quotes (\") to enclose parameters containing spaces.");
}