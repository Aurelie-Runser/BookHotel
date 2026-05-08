
commande créé le container sonar : `docker run --name sonarqube-custom -p 9000:9000 sonarqube:26.4.0.121862-community`

analyser le frontend : `cd frontend && docker run --rm --env-file .env.sonar -v "$(pwd):/usr/src"  -w /usr/src  sonarsource/sonar-scanner-cli`



commandes pour lancer le scan sonarqube au back :
```
dotnet sonarscanner begin /k:"Book-Hotel--Backend" /d:sonar.token="<sonar-token>" /d:sonar.host.url="http://localhost:9000" /d:sonar.cs.opencover.reportsPaths=coverage.xml
```

```
dotnet build --no-incremental
```

```
coverlet .\BookHotel.Tests.Units\bin\Debug\net8.0\BookHotel.Tests.Units.dll --target "dotnet" --targetargs "test --no-build" -f json -o coverage-unit.json
```
coverlet .\BookHotelApi.Tests.Integration\bin\Debug\net8.0\BookHotelApi.Tests.Integration.dll --target "dotnet" --targetargs "test --no-build" -f opencover -o coverage.xml --merge-with coverage-unit.json
```

```
dotnet sonarscanner end /d:sonar.token="<sonar-token>"
```

