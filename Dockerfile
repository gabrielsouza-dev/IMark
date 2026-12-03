# Estágio de build: publica o Blazor WebAssembly como arquivos estáticos
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copia só os .csproj primeiro para aproveitar o cache do restore
COPY IMark.Shared/IMark.Shared.csproj IMark.Shared/
COPY IMark.Web/IMark.Web.csproj IMark.Web/
RUN dotnet restore IMark.Web/IMark.Web.csproj

COPY IMark.Shared/ IMark.Shared/
COPY IMark.Web/ IMark.Web/
RUN dotnet publish IMark.Web/IMark.Web.csproj -c Release -o /out --no-restore

# Estágio final: nginx servindo apenas os arquivos publicados
FROM nginx:alpine AS final
COPY nginx.conf /etc/nginx/templates/default.conf.template
COPY --from=build /out/wwwroot /usr/share/nginx/html
EXPOSE 80
