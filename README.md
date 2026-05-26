# E-Commerce Microservices & API Gateway Implementation

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet" alt=".NET 10" />
  <img src="https://img.shields.io/badge/Architecture-Microservices-blue" alt="Architecture" />
  <img src="https://img.shields.io/badge/API_Gateway-Ocelot-orange" alt="Ocelot Gateway" />
  <img src="https://img.shields.io/badge/Containerization-Docker-2496ED?logo=docker" alt="Docker" />
</p>

This repository contains a simplified, fault-isolated **E-Commerce Microservices Architecture** built using **ASP.NET Core (Targeting .NET 10)**. It decouples product catalog management and order processing into independent services and unifies them behind a single, high-performance **Ocelot API Gateway**.

## 📖 Scenario & Architecture Goal

In a traditional monolithic setup, tight coupling of modules poses a significant single-point-of-failure risk. Under heavy traffic, if the Order module crashes, it can take down the entire application, preventing users from even browsing products.

To address this, this solution implements:
- **Fault Isolation**: If the `OrderService` fails, the `ProductService` remains fully operational.
- **Unified Client Entrypoint**: An `APIGateway` configured with Ocelot abstracts the microservice endpoints so the client only interacts with one domain/port (Port 7000).
- **Independent Deployments**: Demonstrates containerization of services using a multi-stage `Dockerfile` for the `ProductService`.

---

## 🏗️ Architecture Overview

```mermaid
graph TD
    Client[Client Application] -->|https://localhost:7000| Gateway[APIGateway - Ocelot]
    Gateway -->|/gateway/products| ProductService[ProductService - Port 5001]
    Gateway -->|/gateway/orders| OrderService[OrderService - Port 5002]
```

---

## 📂 Project Structure

- **`ProductService`**: A Web API microservice running on port **5001** containing the `ProductsController` with dummy product catalog data.
- **`OrderService`**: A Web API microservice running on port **5002** containing the `OrdersController` with dummy order transaction data.
- **`APIGateway`**: A Web API gateway project running on port **7000**, using Ocelot middleware to route requests dynamically to downstream services.

---

## ⚙️ Configuration Details

### Ocelot Routing Configuration (`ocelot.json`)
The API gateway maps upstream templates to downstream microservices. For development purposes, it ignores self-signed developer SSL certificates using `DangerousAcceptAnyServerCertificateValidator`.

```json
{
  "Routes": [
    {
      "DownstreamPathTemplate": "/api/products",
      "DownstreamScheme": "https",
      "DownstreamHostAndPorts": [
        {
          "Host": "localhost",
          "Port": 5001
        }
      ],
      "UpstreamPathTemplate": "/gateway/products",
      "UpstreamHttpMethod": [ "GET" ],
      "DangerousAcceptAnyServerCertificateValidator": true
    },
    {
      "DownstreamPathTemplate": "/api/orders",
      "DownstreamScheme": "https",
      "DownstreamHostAndPorts": [
        {
          "Host": "localhost",
          "Port": 5002
        }
      ],
      "UpstreamPathTemplate": "/gateway/orders",
      "UpstreamHttpMethod": [ "GET" ],
      "DangerousAcceptAnyServerCertificateValidator": true
    }
  ],
  "GlobalConfiguration": {
    "BaseUrl": "https://localhost:7000"
  }
}
```

---

## 🚀 Running the Services Locally

Ensure you have the [.NET 10 SDK](https://dotnet.microsoft.com/download) installed.

### Step 1: Run ProductService
Open a terminal in the root folder and run:
```bash
dotnet run --project ProductService/ProductService.csproj --launch-profile https
```
This runs on:
- HTTPS: `https://localhost:5001`
- HTTP: `http://localhost:5101`

### Step 2: Run OrderService
Open a second terminal and run:
```bash
dotnet run --project OrderService/OrderService.csproj --launch-profile https
```
This runs on:
- HTTPS: `https://localhost:5002`
- HTTP: `http://localhost:5102`

### Step 3: Run APIGateway
Open a third terminal and run:
```bash
dotnet run --project APIGateway/APIGateway.csproj --launch-profile https
```
This runs on:
- HTTPS: `https://localhost:7000`
- HTTP: `http://localhost:7100`

---

## 🧪 Verification & Testing API Endpoints

You can verify that Ocelot correctly forwards traffic by making requests directly to the API Gateway on port **7000**:

### 1. Fetch Products Catalog (via Gateway)
```bash
curl -k https://localhost:7000/gateway/products
```
**Example Response:**
```json
[
  {
    "id": 1,
    "name": "Laptop",
    "price": 999.99,
    "description": "High-performance laptop"
  },
  {
    "id": 2,
    "name": "Smartphone",
    "price": 699.99,
    "description": "Latest 5G smartphone"
  },
  {
    "id": 3,
    "name": "Wireless Earbuds",
    "price": 149.99,
    "description": "Noise-cancelling earbuds"
  }
]
```

### 2. Fetch Orders History (via Gateway)
```bash
curl -k https://localhost:7000/gateway/orders
```
**Example Response:**
```json
[
  {
    "id": 1001,
    "orderDate": "2026-05-23T22:47:53.158Z",
    "totalAmount": 1149.98,
    "itemsCount": 2
  },
  {
    "id": 1002,
    "orderDate": "2026-05-24T22:47:53.158Z",
    "totalAmount": 699.99,
    "itemsCount": 1
  }
]
```

---

## 🐳 Containerization (Docker Support)

The `ProductService` has been containerized for independent microservice deployment.

### Build and Run the Docker Container:
Navigate to the `ProductService` directory and execute:

1. **Build the Docker Image**:
   ```bash
   docker build -t productservice .
   ```

2. **Run the Container locally**:
   ```bash
   docker run -d -p 5001:80 productservice
   ```

3. **Verify the containerized endpoint**:
   ```bash
   curl http://localhost:5001/api/products
   ```

## Author

**Giridhar Gopal** 

## License

This project is created for educational and assignment purposes.


   
