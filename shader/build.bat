@echo off
rem Recompile le shader. A relancer apres CHAQUE modification de silhouette.fx :
rem le mod embarque le bytecode, pas la source.
rem fx_2_0 est le profil que MojoShader (FNA) sait lire ; lavertissement
rem "Effects deprecated for D3DCompiler_47" est normal.

set FXC="C:\Program Files (x86)\Windows Kits\10\bin\10.0.22621.0\x64\fxc.exe"
set HERE=%~dp0

%FXC% /T fx_2_0 /Fo "%HERE%..\ModFile\Content\Shaders\silhouette.fxb" "%HERE%silhouette.fx"
