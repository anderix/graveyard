@echo off
mkdir bin
cd src
@echo on
csc /out:../bin/GDBC.dll /target:library /recurse:*.cs
@echo off
cd ..
pause