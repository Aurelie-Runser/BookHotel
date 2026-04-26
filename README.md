
commande créé le container sonar : `docker run --name sonarqube-custom -p 9000:9000 sonarqube:26.4.0.121862-community`

analyser le frontend : `cd frontend && docker run --rm --env-file .env.sonar -v "$(pwd):/usr/src"  -w /usr/src  sonarsource/sonar-scanner-cli`



commandes pour lancer le scan sonarqube au back :
```
dotnet sonarscanner begin /k:"Book-Hotel--Backend" /d:sonar.host.url="http://localhost:9000"  /d:sonar.token=SONAR_TOKEN
```
```
dotnet build
```

```
dotnet sonarscanner end /d:sonar.token=SONAR_TOKEN
```

