.PHONY: run test clean format install

run:
	dotnet run --project src/app/HWGA.csproj

test:
	dotnet test src/HWGA.slnx

format:
	csharpier format src/HWGA.slnx
	dotnet format style src/HWGA.slnx

install:
	dotnet tool install -g csharpier
	dotnet tool install -g dotnet-format
	dotnet restore src/HWGA.slnx

clean:
	dotnet clean src/HWGA.slnx
	dotnet nuget locals all --clear
