// Include anderix-jshell.0.1.js
eval(new ActiveXObject('Scripting.FileSystemObject').OpenTextFile(new ActiveXObject('WScript.Shell').ExpandEnvironmentStrings("%anderix%") + '\\anderix-jshell.0.1.js').ReadAll());
//////////////////////////////////////////////////////////

var sh = new Shell();
sh.echo('The %anderix% environment variable is set up correctly.');