# 🏦 AI Wealth Management Platform

[![.NET 10](https://img.shields.io/badge/.NET-10.0-512bd4?logo=dotnet)](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
[![Semantic Kernel](https://img.shields.io/badge/AI-Semantic_Kernel-blue)](https://learn.microsoft.com/en-us/semantic-kernel/)
[![RAG](https://img.shields.io/badge/Search-RAG_Qdrant-success)](https://qdrant.tech/)

A state-of-the-art wealth management platform that combines **microservices architecture** with **agentic AI** to provide personalized financial advice and portfolio analysis.

---

## 🏗️ Architecture

The platform uses a **BFF (Backend for Frontend)** pattern with **SignalR** for real-time updates and an **Ocelot Gateway** for microservices routing.

```mermaid
graph TD
    User([Client Browser]) -->|Next.js| BFF[BFF .NET + SignalR]
    BFF -->|Ocelot| Gateway[API Gateway]
    
    Gateway --> Advisor[Advisor Service - AI Agent]
    Gateway --> Portfolio[Portfolio Service - gRPC]
    Gateway --> Document[Document Service - RAG]
    Gateway --> Pricing[Pricing Service - Redis]
    
    Advisor -->|Plugins| Portfolio
    Advisor -->|Search| Document
```

---

## 🚀 Key Features

*   **AI Advisor Agents**: Powered by **Semantic Kernel**, using stepwise planning to solve complex financial goals.
*   **RAG (Retrieval-Augmented Generation)**: Answers client questions by searching through financial reports stored in **Qdrant**.
*   **Real-time Portfolios**: Instant allocation updates pushed via **SignalR**.
*   **High-Perf Pricing**: Market data cached in **Redis** for sub-millisecond access.
*   **Vector Search**: Specialized **Document Service** for indexing and retrieving investment research.

---

## ⚙️ Quick Start

### 1. Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- **Azure OpenAI / OpenAI API Key**

### 2. Launching
```bash
docker-compose up --build
```

---

*Redefining wealth management through the power of Agentic AI.*
