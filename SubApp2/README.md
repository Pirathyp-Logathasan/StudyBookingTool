# SubApp2 EXPIRED



# Development tools for SubApp2

On MacOS or Linux use `start-test.sh` to start both the mock server that mocks a real server and it's endpoints, and the vite server in unison.

Firstly copy the .env.example to .env and change eventual settings
```
cp .env.example .env
```

Install requirements
```
cd express-mock
npm install

cd ../vite/SubApp2
npm install
```

Starting with commands
```
cd ../../
(cd ./express-mock && node server.js) & (cd ./vite/SubApp2 && npm run dev)
```
or use the script `start-test.sh`



Versions:
```
$ node -v
v25.9.0
$ npm -v
11.12.1
```