///////////////////////////////////////////////////////////////
//  This library has dependencies on WSH, cygwin (tail, sed), curl, wget, 7-Zip, and mysql
///////////////////////////////////////////////////////////////

/*
Copyright (C) MMX-MMXIX by Anderix. Written by David M. Anderson. All rights reserved.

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

function curl(url, headers, data, outputfile, shell) {
	if (shell == undefined ) shell = new Shell();
	shell.cmd('curl "' + url + '" ' + headers + ' ' + data + ' --compressed > ' + outputfile);
}

function remove_first_row(inputfile, outputfile, shell) {
	if (shell == undefined ) shell = new Shell();
	shell.cmd('tail -n +2 ' + inputfile + ' > ' + outputfile);
}

function add_comma_at_start_of_line(inputfile, outputfile, shell) {
	if (shell == undefined ) shell = new Shell();
	shell.cmd('sed "s/^/,/g" ' + inputfile + ' > ' + outputfile);
}

function unzip(zipfile, shell) {
	if (shell == undefined ) shell = new Shell();
	shell.cmd('7z x \"' + zipfile + '\"');
}

function wgetFile(url, shell) {
	if (shell == undefined ) shell = new Shell();
	shell.cmd('wget ' + url + ' --no-check-certificate');
}

function Shell() {
	this.shell = function() { return new ActiveXObject('WScript.Shell'); };  // See: https://msdn.microsoft.com/en-us/library/aew9yb99(v=vs.84).aspx
	this.network = function() { return new ActiveXObject('WScript.Network'); }; // See: https://msdn.microsoft.com/en-us/library/s6wt333f(v=vs.84).aspx
	this.filesystem = function() { return new ActiveXObject("Scripting.FileSystemObject"); }; // See: https://msdn.microsoft.com/en-us/library/6kxy1a51(v=vs.84).aspx
	this.args = function() {
		var wargs = WScript.Arguments;
		var args = [];
		for ( var i = 0; i < wargs.Length; i++ ) {
			args[i] = wargs.Item(i);
		}
		return args;
	};
	this.workingDirectory = function(newdir) {
		if ( newdir == undefined ) {
			return this.shell().CurrentDirectory;
		} else {
			this.shell().CurrentDirectory = newdir;
		}
	};
	this.getenv = function(env_variable, scope) {
		if ( scope == undefined ) scope = 'SYSTEM';
		return this.shell().Environment(scope)(env_variable);
	};
	this.setenv = function(env_variable, env_value, scope) { //throws 'permission denied' exception if setting SYSTEM evariable without elevated permissions
		if ( scope == undefined ) scope = 'SYSTEM';
		this.shell().Environment(scope)(env_variable) = env_value;
	};
	this.cmd = function(cmd, wait, visible) {  // See: https://msdn.microsoft.com/en-us/library/d5fk67ky(v=vs.84).aspx
		if ( wait == undefined ) wait = true;
		if ( visible == undefined ) {
			visible = 0;
		} else if ( visible == true ) {
			visible = 5;
		} else if ( visible == false ) {
			visible = 0;
		}
		return this.shell().Run('cmd /c '+cmd, visible, wait); 
	}; 
	this.del = function(file_to_delete) {
		return this.cmd('del /F /Q \"'+ file_to_delete + '\"'); 
	};
	this.run = function(cmd, wait, visible) {  // See: https://msdn.microsoft.com/en-us/library/d5fk67ky(v=vs.84).aspx
		if ( wait == undefined ) wait = true;
		if ( visible == undefined ) {
			visible = 5;
		} else if ( visible == true ) {
			visible = 5;
		} else if ( visible == false ) {
			visible = 0;
		}
		return this.shell().Run(cmd, visible, wait); 
	}; 
	this.echo = function(txt) { WScript.Echo(txt); };
	this.wait = function(milliseconds) { WScript.Sleep(milliseconds); };
	this.prompt = function(message, title, msgtype) { // See: https://msdn.microsoft.com/en-us/library/x83z1d9f(v=vs.84).aspx
		if ( title == undefined ) title = 'Message';
		if ( msgtype == undefined ) msgtype = 0;
		return this.shell().Popup(message, 0, title, msgtype);
	};
	this.promptBox = function(message, title, icon, buttons) {
		if ( title == undefined ) title = 'Message';
		if ( buttons == undefined ) buttons = 'Ok';
		var buttonValue = 0;
		if ( buttons == 'Ok') {
			buttonValue = 0;
		} else if ( buttons == 'OkCancel' ) {
			buttonValue = 1;
		} else if ( buttons == 'AbortRetryIgnore' ) {
			buttonValue = 2;
		} else if ( buttons == 'YesNoCancel' ) {
			buttonValue = 3;
		} else if ( buttons == 'YesNo' ) {
			buttonValue = 4;
		} else if ( buttons == 'RetryCancel' ) {
			buttonValue = 5;
		} else if ( buttons == 'CancelTryagainContinue' ) {
			buttonValue = 6;
		}
		if ( icon == undefined ) icon = 'Information';
		var iconValue = 64;
		if ( icon == 'Information') {
			iconValue = 64;
		} else if ( icon == 'Exclamation' ) {
			iconValue = 48;
		} else if ( icon == 'Question' ) {
			iconValue = 32;
		} else if ( icon == 'Stop' ) {
			iconValue = 16; 
		}
		var msgtype = iconValue + buttonValue;
		var response = this.prompt(message, title, msgtype);
		var rval = '';
		switch ( response ) {
			case 1:
				rval = 'Ok';
				break;
			case 2:
				rval = 'Cancel';
				break;
			case 3:
				rval = 'Abort';
				break;
			case 4:
				rval = 'Retry';
				break;
			case 5:
				rval = 'Ignore';
				break;
			case 6:
				rval = 'Yes';
				break;
			case 7:
				rval = 'No';
				break;
			case 10:
				rval = 'Tryagain';
				break;
			case 11:
				rval = 'Continue';
				break;
		}
		return rval;
	};
	this.promptInformation = function(message, title, buttons) {
		if ( title == undefined ) title = 'Information';
		if ( buttons == undefined ) buttons = 'Ok';
		return this.promptBox(message, title, 'Information', buttons);
	};
	this.promptQuestion = function(message, title, buttons) {
		if ( title == undefined ) title = 'Question';
		if ( buttons == undefined ) buttons = 'Ok';
		return this.promptBox(message, title, 'Question', buttons);
	};
	this.promptExclamation = function(message, title, buttons) {
		if ( title == undefined ) title = 'Exclamation';
		if ( buttons == undefined ) buttons = 'Ok';
		return this.promptBox(message, title, 'Exclamation', buttons);
	};
	this.promptStop = function(message, title, buttons) {
		if ( title == undefined ) title = 'Stop';
		if ( buttons == undefined ) buttons = 'Ok';
		return this.promptBox(message, title, 'Stop', buttons);
	};
	this.log = function(message, logfile) {
		if ( logfile == undefined ) logfile = 'log.txt';
		this.cmd('echo ' + new Date().toYearMonthDayTime() + ' ' + message + ' >>\"' + logfile + '\"');
	};
	this.readFile = function(file) {
		var fileStream = this.filesystem().OpenTextFile(file);
		var fileData = fileStream.ReadAll();
		fileStream.Close();
		return fileData;
	};
	this.writeFile = function(file, contents) {
		var fileStream = this.filesystem().OpenTextFile(file, 2, true);
		fileStream.Write(contents);
		fileStream.Close();
	};
	this.appendFile = function(file, contents) {
		var fileStream = this.filesystem().OpenTextFile(file, 8, true);
		fileStream.Write(contents);
		fileStream.Close();
	};
	this.parseJson = function(json_string) {
		return eval('(' + json_string + ')');
	};
	this.parseJsonFromFile = function(file) {
		return this.parseJson(this.readFile(file));
	};
	this.scheduleTask = function(taskname, program, date, time, user, passwd) {
		if ( user == undefined ) {
			user = '';
		} else {
			user = ' /RU ' + user;
		}
		if ( passwd == undefined ) {
			passwd = '';
		} else {
			passwd = ' /RP ' + passwd;
		}
		this.cmd('schtasks /create' + user + passwd + ' /SC ONCE /TN "' + taskname + '" /TR "' + program + '" /ST ' + time + ' /SD ' + date + ' /F');
	};
	this.setTimezone = function(timezone) {
		if ( timezone == undefined ) timezone = 'Central Standard Time';
		this.cmd('tzutil /s \"' + timezone + '\"');
	};
	this.disableIEESC = function(explorer_restart) {
		if ( explorer_restart == undefined ) explorer_restart = true;
		var sh = this.shell();
		sh.RegWrite('HKLM\\SOFTWARE\\Microsoft\\Active Setup\\Installed Components\\{A509B1A7-37EF-4b3f-8CFC-4F3A74704073}\\IsInstalled', 0, 'REG_DWORD');
		sh.RegWrite('HKLM\\SOFTWARE\\Microsoft\\Active Setup\\Installed Components\\{A509B1A8-37EF-4b3f-8CFC-4F3A74704073}\\IsInstalled', 0, 'REG_DWORD');
		if ( explorer_restart ) this.restartExplorer();
	};
	this.allowIEDownloads = function() {
		this.shell().RegWrite('HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Internet Settings\\Zones\\3\\1803', 0, 'REG_DWORD');
	};
	this.disableUAC = function(explorer_restart) {
		if ( explorer_restart == undefined ) explorer_restart = true;
		this.shell().RegWrite('HKLM\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System\\ConsentPromptBehaviorAdmin', 0, 'REG_DWORD');
		if ( explorer_restart ) this.restartExplorer();
	};
	this.showFileExtensions = function(explorer_restart) {
		if ( explorer_restart == undefined ) explorer_restart = true;
		this.shell().RegWrite('HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced\\HideFileExt', 0, 'REG_DWORD');
		if ( explorer_restart ) this.restartExplorer();
	};
	this.showHiddenFiles = function(explorer_restart) {
		if ( explorer_restart == undefined ) explorer_restart = true;
		this.shell().RegWrite('HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced\\Hidden', 1, 'REG_DWORD');
		if ( explorer_restart ) this.restartExplorer();
	};
	this.restartExplorer = function() {
		this.cmd('taskkill /IM explorer.exe /F & explorer.exe');
	};
	this.joinDomain = function(domain, user, passwd, restart) {
		if ( restart == undefined ) restart = false;
		this.cmd('netdom join %COMPUTERNAME% /domain:' + domain + ' /userd:' + user + ' /passwordd:' + passwd + ( restart ? ' /reboot:0' : '' ) );
	};
	this.systemRestart = function() {
		this.cmd('shutdown /r');
	};
	this.openPort = function(port) {
		this.cmd('netsh advfirewall firewall add rule name=\"Open Port ' + port + '\" dir=in action=allow protocol=TCP localport=' + port);
	};
}

function MySQL(host, user, passwd, dbname, shell) {
	if ( shell == undefined ) { 
		this.shell = new Shell(); 
	} else {
		this.shell = shell;
	};
	this.host = host;
	this.user = user;
	this.passwd = passwd;
	this.dbname = dbname;
	this.query = function(sql, results_file) {
		if ( results_file == undefined ) { 
			results_file = '';
		} else {
			results_file = ' > ' + results_file;
		}
		return this.shell.cmd('mysql -h ' + this.host + ' -u ' + this.user + (this.passwd==''?'':' -p' + this.passwd) + ' -D ' + this.dbname + ' -e "' + sql + '"' + results_file);
	};
	this.loadCSV = function(csvfile, table) {
		sh.cmd('echo >import.sql LOAD DATA LOCAL INFILE \'' + csvfile + '\' INTO TABLE ' + table + ' FIELDS TERMINATED BY \',\' ENCLOSED BY \'"\' LINES TERMINATED BY \'\\n\'');
		sh.cmd('mysql -h ' + this.host + ' -u ' + this.user + (this.passwd==''?'':' -p' + this.passwd) + ' ' + this.dbname + ' 2>NUL < import.sql');
		sh.cmd('del import.sql');
	};
}

String.prototype.replaceAll = function(search, replacement) {
	return this.replace(new RegExp(search, 'g'), replacement);
};

Date.prototype.toYearMonthDay = function() {
	return this.getYear() + '-' + (this.getMonth()+1).pad2() + '-' + (this.getDate()).pad2();
};

Date.prototype.toMonthDayYear = function() {
	return (this.getMonth()+1).pad2() + '/' + (this.getDate()).pad2() + '/' + this.getYear();
};

Date.prototype.toHoursMinutesSeconds = function() {
	return this.getHours().pad2() + ':' + this.getMinutes().pad2() + ':' + this.getSeconds().pad2();
};

Date.prototype.toHoursMinutes = function() {
	return this.getHours().pad2() + ':' + this.getMinutes().pad2();
};

Date.prototype.toYearMonthDayTime = function() {
	return this.toYearMonthDay() + ' ' + this.toHoursMinutesSeconds();
};

Date.prototype.addYears = function(number_to_add) {
	this.setYear(this.getFullYear() + parseInt(number_to_add));
	return this;
};

Date.prototype.addMonths = function(number_to_add) {
	this.setMonth(this.getMonth() + parseInt(number_to_add));
	return this;
};

Date.prototype.addDays = function(number_to_add) {
	this.setDate(this.getDate() + parseInt(number_to_add));
	return this;
};

Date.prototype.addHours = function(number_to_add) {
	this.setHours(this.getHours() + parseInt(number_to_add));
	return this;
};

Date.prototype.addMinutes = function(number_to_add) {
	this.setMinutes(this.getMinutes() + parseInt(number_to_add));
	return this;
};

Date.prototype.addSeconds = function(number_to_add) {
	this.setSeconds(this.getSeconds() + parseInt(number_to_add));
	return this;
};

Number.prototype.pad2 = function() {
	return ( this < 10 ? '0' : '' ) + this;
};

Number.prototype.pad3 = function() {
	var pad;
	if ( this < 10 ) {
		pad = '000';
	} else if ( this < 100 ) {
		pad = '00';
	} else {
		pad = '';
	}
	return pad + this;
};

Number.prototype.pad4 = function() {
	var pad;
	if ( this < 10 ) {
		pad = '000';
	} else if ( this < 100 ) {
		pad = '00';
	} else if ( this < 1000 ) {
		pad = '0';
	} else {
		pad = '';
	}
	return pad + this;
};
