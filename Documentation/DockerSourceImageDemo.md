# Docker Source Image Demo


## Arttu: Build and publish the original image

Build an image from the API project:

```powershell
docker build `
  -t aittit/hotel-reservation-api:1.0-original `
  .\backend\HotelReservation.Api
```

Publish the original image:

```powershell
docker push aittit/hotel-reservation-api:1.0-original
```

The tag `1.0-original` now on Docker hub.

## Teemu: Retrieve source from the image

Pull image:

```powershell
docker pull aittit/hotel-reservation-api:1.0-original
```

List containers if the existing container ID is needed:

```powershell
docker ps -a
```

For a new, reproducible test, create a stopped container directly:

```powershell
docker create `
  --name hotel-source-teemu `
  aittit/hotel-reservation-api:1.0-original
```

Copy the source from the container to the local machine:

```powershell
docker cp hotel-source-teemu:/app/src .\teemu-source
```

Inspect the copied source and remove the temporary container:

```powershell
Get-ChildItem .\teemu-source
docker rm hotel-source-teemu
```

`docker cp` reads files from a container, not from an image directly. A stopped container created with `docker create` is sufficient.

## Teemu: Make a visible change

Open:

```text
.\teemu-source\Program.cs
```

Change the health endpoint so the modification is easy to demonstrate:

```csharp
app.MapGet(
    "/health",
    () => "Hotel Reservation API - modified by Teemu")
    .ExcludeFromDescription();
```

## Teemu: Build and publish the modified image

Build from the source extracted by `docker cp`:

```powershell
cd .\teemu-source

docker build  -t crowidev hotel-reservation-api:2.0-teemu .
```

Publish the modified image:

```powershell
docker push crowidev/hotel-reservation-api:2.0-teemu
```


## Arttu: Run the modified image

Pull the image:

```powershell
docker pull crowidev/hotel-reservation-api:2.0-teemu
```

In `backend\docker-compose.yml`, temporarily replace the API service's `build:` setting:

```yaml
build: ./HotelReservation.Api
```

with:

```yaml
image: crowidev/hotel-reservation-api:2.0-teemu
```

Start the API and its database:

```powershell
cd .\backend
docker compose up -d --pull always
```

Verify the new application response by navigating to this address:

```powershell
http://localhost:5047/health
```

Show the running containers:

```powershell
docker compose ps
```

Show the API logs:

```powershell
docker compose logs api
```


To stop the assignment stack after the demonstration:

```powershell
cd .\backend
docker compose down
```

Do not use `docker compose down -v` unless deleting the local demonstration database is intended.


```
docker image rm <student>/hotel-reservation-api:1.0-original
```
