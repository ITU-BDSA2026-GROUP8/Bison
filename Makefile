.PHONY: run build test curl listen listenall kill

run:
	dotnet run --project src/Bison.Razor/Bison.Razor.csproj

build:
	dotnet build

test:
	dotnet test

curl:
	curl http://localhost:5273

listen:
	lsof -t -i:5273

listenall:
	lsof -nP -iTCP:5273 -sTCP:LISTEN

kill:
	kill `lsof -t -i:5273`