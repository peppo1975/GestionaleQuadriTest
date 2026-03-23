git init
git status
git add .
"git commit -m date +%F_%T"
git commit -m "`date +\"%F_%T\"`"
git remote add origin https://github.com/peppo1975/GestionaleQuadriTest.git
git push -u origin master