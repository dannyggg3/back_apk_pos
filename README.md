# FacData API - Backend POS para Aplicación Móvil

## 📋 Descripción

**FacData API** es un backend completo desarrollado con ASP.NET Core 3.1 que funciona como servidor central para una aplicación móvil de punto de venta (POS). Proporciona servicios REST API para gestión de ventas, productos, clientes, procesamiento de pagos con PayPhone, y comunicación en tiempo real mediante WebSockets y MQTT. Diseñado específicamente para comercios en Ecuador con soporte para facturación electrónica y múltiples puntos de venta.

## 🚀 Tipo de Proyecto

**API REST Backend** - Sistema de Punto de Venta (POS) Empresarial

## 🛠️ Tecnologías Utilizadas

- **ASP.NET Core 3.1** - Framework web principal
- **C#** - Lenguaje de programación
- **MySQL 8.0.30** - Base de datos relacional
- **JWT Authentication** - Autenticación con tokens
- **WebSockets** - Comunicación en tiempo real
- **MQTT 3.0.15** - Protocolo de mensajería pub/sub

## 📚 Frameworks y Librerías

### Backend Core
- **ASP.NET Core 3.1** - Framework web
- **MySql.Data 8.0.30** - Conector MySQL/ADO.NET
- **System.IdentityModel.Tokens.Jwt** - Autenticación JWT

### Seguridad
- **BCrypt.Net-Next 4.0.3** - Hashing de contraseñas
- **CryptSharp** - Encriptación adicional

### Comunicación
- **MQTTnet 3.0.15** - Broker MQTT para pub/sub
- **WebSockets** - Comunicación bidireccional en tiempo real
- **RestSharp 106.11.7** - Cliente HTTP para APIs externas

### Utilidades
- **Newtonsoft.Json 13.0.1** - Serialización JSON
- **QRCoder 1.4.1** - Generación de códigos QR
- **Swashbuckle.AspNetCore 6.1.4** - Documentación Swagger/OpenAPI

## 🏗️ Arquitectura

### Patrón: Arquitectura en Capas + Repository Pattern

```
┌─────────────────────────────────────────┐
│      Aplicación Móvil (Cliente)          │
│         Android/iOS APK                  │
└───────────────┬─────────────────────────┘
                │ HTTP/REST + WebSockets + MQTT
                ↓
┌───────────────┴─────────────────────────┐
│    Controllers (API Endpoints)          │
│  Access | Sale | Product | Client       │
└───────────────┬─────────────────────────┘
                │
┌───────────────┴─────────────────────────┐
│    Core (Lógica de Negocio)             │
│  AccesoCore | SaleCore | ProductCore    │
│  ClientCore | PayPhoneCore              │
└───────────────┬─────────────────────────┘
                │
┌───────────────┴─────────────────────────┐
│    Dalc (Data Access Layer)             │
│    Repository Pattern + ADO.NET         │
└───────────────┬─────────────────────────┘
                │
┌───────────────┴─────────────────────────┐
│         MySQL Database                   │
│    (Almacena: ventas, productos, etc.)  │
└─────────────────────────────────────────┘

┌─────────────────────────────────────────┐
│    Comunicación en Tiempo Real          │
│  WebSocket Manager + MQTT Broker        │
└─────────────────────────────────────────┘
```

## 📁 Estructura del Proyecto

```
API_BE_FD/
├── Controllers/               # 5 controladores REST
│   ├── AccessController.cs   # Autenticación (usuario, RUC)
│   ├── SaleController.cs     # Transacciones y ventas
│   ├── ProductController.cs  # Gestión de productos
│   ├── ClientController.cs   # Gestión de clientes
│   └── PayPhoneController.cs # Integración de pagos
│
├── Core/                      # Lógica de negocio (6 módulos)
│   ├── Seguridad/
│   │   └── AccesoCore.cs     # Validación y JWT
│   ├── Sale/
│   │   └── SaleCore.cs       # Operaciones de venta (992 líneas)
│   ├── Product/
│   │   └── ProductCore.cs    # Catálogo de productos
│   ├── Client/
│   │   └── ClientCore.cs     # Gestión de clientes
│   ├── PayMethod/
│   │   └── PayPhoneCore.cs   # Procesamiento de pagos
│   ├── Log/
│   │   └── WsPedidosLogs.cs  # Auditoría de transacciones
│   └── ConexionCore.cs       # Administración de conexiones
│
├── Models/                    # Entidades y DTOs
│   ├── BaseResponse.cs       # Clases de dominio extensas
│   └── ReturnsModels.cs      # Modelos de respuesta API
│
├── WebSockets/                # Comunicación en tiempo real
│   ├── WebSocketHandler.cs
│   ├── ChatRoomHandler.cs    # Manejador de sala de chat
│   ├── WebSocketConnectionManager.cs
│   ├── WebSocketManagerMiddleware.cs
│   └── WebSocketExtensions.cs
│
├── MQTT/                      # Mensajería pub/sub
│   └── MQTT.cs               # Cliente y broker MQTT
│
├── Utilidades/                # Funciones auxiliares
│   ├── ProcesosBase.cs       # CRUD genérico de BD
│   ├── GeneralidadesUtilidades.cs
│   └── DistanciaGeoReferencia.cs # Cálculos geográficos
│
├── Startup.cs                 # Configuración de servicios
├── Program.cs                 # Punto de entrada (Puerto 7771)
├── appsettings.json           # Configuración general
└── API_BE_FD.csproj           # Definición del proyecto
```

## ✨ Características Principales

### 🔐 Autenticación JWT Robusta
- Login con usuario, contraseña y RUC
- Generación de tokens JWT con expiración configurable (24 horas)
- Validación de emisor, audiencia y firma
- Encriptación de contraseñas con BCrypt
- Clave secreta: `FAC2022DATATOKEN_KEY`

### 💰 Gestión de Transacciones de Venta

**Endpoints principales:**
- `POST /api/sale/insert-producto-transaccion` - Agregar producto a venta
- `POST /api/sale/activar-transaccion` - Confirmar venta
- `DELETE /api/sale/eliminar-transaccion` - Cancelar venta
- `GET /api/sale/validar-pagos` - Validar procesamiento de pagos

**Funcionalidades:**
- Inserción de productos en transacciones
- Cálculo automático de totales e impuestos
- Activación de transacciones (confirmación)
- Eliminación de transacciones (cancelación)
- Validación de métodos de pago
- Logging automático de todas las operaciones

### 📦 Gestión de Catálogo de Productos

**Endpoints:**
- `GET /api/product/buscar-productos` - Búsqueda y filtrado
- `GET /api/product/categorias` - Listar categorías
- `GET /api/product/impuestos` - Obtener impuestos configurados

**Características:**
- Búsqueda avanzada con filtros
- Sistema de categorías jerárquicas
- Gestión de impuestos (IVA, ICE, etc.)
- Taxonomía de productos
- Generación de códigos QR por producto

### 👥 Gestión de Clientes

**Endpoints:**
- `GET /api/client/clientes` - Listar todos los clientes
- `POST /api/client/crear-cliente` - Alta de cliente
- `PUT /api/client/actualizar-cliente` - Modificación
- `DELETE /api/client/eliminar-cliente` - Baja

### 💳 Integración con PayPhone

**Endpoints:**
- `POST /api/payphone/procesar-pago` - Iniciar transacción
- `GET /api/payphone/validar-pago/{id}` - Verificar estado
- `POST /api/payphone/cancelar-pago` - Anular transacción

**Características:**
- Procesamiento de pagos con tarjeta
- Generación de enlaces de pago
- Validación de transacciones
- Manejo de impuestos y deducciones
- Callbacks para confirmación

### 🔄 Comunicación en Tiempo Real

**WebSockets:**
- Conexiones bidireccionales persistentes
- ChatRoomHandler para múltiples clientes
- Gestión de conexiones con WebSocketConnectionManager
- Middleware personalizado para manejo de mensajes

**MQTT:**
- Protocolo pub/sub para eventos
- Broker MQTT integrado (MQTTnet)
- Publicación de eventos de ventas
- Suscripción a actualizaciones de inventario

### 📊 Reportes y Auditoría

**Logging de Transacciones:**
- Registro automático en `WsPedidosLogs`
- Auditoría de todas las ventas
- Seguimiento de cambios
- Trazabilidad completa

## 🔧 Instalación

### Prerrequisitos

- .NET Core 3.1 SDK
- MySQL 8.0+
- Visual Studio 2019+ o VS Code
- Postman o similar (para pruebas de API)

### Pasos de Instalación

1. **Clonar el repositorio**
```bash
git clone https://github.com/dannyggg3/back_apk_pos.git
cd back_apk_pos/API_BE_FD
```

2. **Restaurar paquetes NuGet**
```bash
dotnet restore
```

3. **Configurar base de datos**

Editar `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "server=127.0.0.1;port=3306;database=0503804320001;user=root;password=tu_password"
  },
  "Jwt": {
    "Key": "FAC2022DATATOKEN_KEY",
    "Issuer": "https://facdata.com",
    "Audience": "https://facdata.com",
    "ExpireMinutes": 1440
  }
}
```

4. **Crear base de datos MySQL**
```sql
CREATE DATABASE `0503804320001` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
```

5. **Ejecutar migraciones** (si existen scripts SQL)
```bash
mysql -u root -p 0503804320001 < database/schema.sql
```

6. **Compilar el proyecto**
```bash
dotnet build
```

7. **Ejecutar la aplicación**
```bash
dotnet run
```

La API estará disponible en: `http://localhost:7771`

## 💻 Uso

### Documentación Swagger

Acceder a la documentación interactiva:
```
http://localhost:7771/swagger
```

### Ejemplo: Autenticación

**Request:**
```bash
curl -X POST http://localhost:7771/api/access/login \
  -H "Content-Type: application/json" \
  -d '{
    "usuario": "admin",
    "clave": "password123",
    "ruc": "0503804320001"
  }'
```

**Response:**
```json
{
  "procesoCorrecto": true,
  "retorno": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "usuario": {
      "id": 1,
      "nombre": "Admin User",
      "ruc": "0503804320001",
      "rol": "Administrador"
    },
    "expiracion": "2024-11-15T23:59:59"
  }
}
```

### Ejemplo: Crear Transacción de Venta

**Request:**
```bash
curl -X POST http://localhost:7771/api/sale/insert-producto-transaccion \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json" \
  -d '{
    "transaccionId": 12345,
    "productoId": 789,
    "cantidad": 2,
    "precio": 25.50,
    "impuesto": 3.06,
    "descuento": 0
  }'
```

### Ejemplo: Procesar Pago con PayPhone

**Request:**
```bash
curl -X POST http://localhost:7771/api/payphone/procesar-pago \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json" \
  -d '{
    "transaccionId": 12345,
    "monto": 54.06,
    "clienteEmail": "cliente@example.com",
    "clienteTelefono": "+593991234567"
  }'
```

## 🔌 API Endpoints Principales

### Autenticación
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| POST | `/api/access/login` | Autenticar usuario y obtener JWT |
| POST | `/api/access/validar-token` | Validar token vigente |

### Ventas
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| POST | `/api/sale/insert-producto-transaccion` | Agregar producto a venta |
| POST | `/api/sale/activar-transaccion` | Confirmar y cerrar venta |
| DELETE | `/api/sale/eliminar-transaccion/{id}` | Cancelar venta |
| GET | `/api/sale/validar-pagos` | Validar pagos procesados |

### Productos
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/product/buscar-productos?q={query}` | Buscar productos |
| GET | `/api/product/categorias` | Listar categorías |
| GET | `/api/product/impuestos` | Obtener impuestos |

### Clientes
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/client/clientes` | Listar clientes |
| POST | `/api/client/crear-cliente` | Crear cliente |
| PUT | `/api/client/actualizar-cliente/{id}` | Actualizar cliente |
| DELETE | `/api/client/eliminar-cliente/{id}` | Eliminar cliente |

### PayPhone
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| POST | `/api/payphone/procesar-pago` | Procesar pago |
| GET | `/api/payphone/validar-pago/{id}` | Verificar estado de pago |

## 📊 Estadísticas del Proyecto

| Métrica | Valor |
|---------|-------|
| Controladores | 5 |
| Módulos Core | 6 |
| Archivos C# | 26 |
| Líneas de código (SaleCore) | 992 |
| Librerías NuGet | 10+ |
| Puerto de ejecución | 7771 |

## 🔒 Seguridad

### Implementadas
- ✅ Autenticación JWT con expiración
- ✅ CORS configurado (permite todos los orígenes en desarrollo)
- ✅ Encriptación de contraseñas con BCrypt
- ✅ Validación de tokens en cada request
- ✅ Conexiones MySQL con parámetros preparados

### Recomendaciones para Producción
- [ ] Configurar CORS restrictivo (solo dominios autorizados)
- [ ] Implementar rate limiting
- [ ] Agregar HTTPS obligatorio
- [ ] Mover secretos a Azure Key Vault o similar
- [ ] Implementar refresh tokens
- [ ] Agregar logging de seguridad (intentos fallidos)
- [ ] Validación de entrada más estricta

## 🧪 Testing

```bash
# Ejecutar tests unitarios
dotnet test

# Ejecutar con cobertura
dotnet test /p:CollectCoverage=true
```

## 🚀 Despliegue

### Docker (Recomendado)

```bash
# Build de imagen
docker build -t facdata-api:latest .

# Ejecutar contenedor
docker run -d -p 7771:7771 \
  -e ConnectionStrings__DefaultConnection="server=mysql_host;database=facdata;user=root;password=secret" \
  facdata-api:latest
```

### IIS (Windows Server)

1. Publicar proyecto:
```bash
dotnet publish -c Release -o ./publish
```

2. Copiar carpeta `publish` a servidor IIS

3. Configurar Application Pool (.NET Core)

4. Asignar puerto 7771 o configurar reverse proxy

### Linux (con systemd)

```bash
# Publicar aplicación
dotnet publish -c Release -o /var/www/facdata-api

# Crear servicio systemd
sudo nano /etc/systemd/system/facdata-api.service
```

Contenido del servicio:
```ini
[Unit]
Description=FacData POS API

[Service]
WorkingDirectory=/var/www/facdata-api
ExecStart=/usr/bin/dotnet /var/www/facdata-api/API_BE_FD.dll
Restart=always
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=ASPNETCORE_URLS=http://0.0.0.0:7771

[Install]
WantedBy=multi-user.target
```

Iniciar servicio:
```bash
sudo systemctl enable facdata-api
sudo systemctl start facdata-api
```

## 📈 Configuración Avanzada

### MQTT Broker

Configurar en `appsettings.json`:
```json
{
  "MQTT": {
    "Server": "broker.hivemq.com",
    "Port": 1883,
    "ClientId": "facdata-api",
    "Topic": "facdata/ventas/#"
  }
}
```

### WebSockets

Configurado automáticamente en `Startup.cs`:
```csharp
app.UseWebSockets();
app.MapWebSocketManager("/ws", serviceProvider.GetService<ChatRoomHandler>());
```

Cliente puede conectarse a: `ws://localhost:7771/ws`

## 🛠️ Troubleshooting

| Problema | Solución |
|----------|----------|
| Puerto 7771 en uso | Cambiar puerto en `launchSettings.json` |
| Error de conexión MySQL | Verificar credenciales en `appsettings.json` |
| JWT inválido | Regenerar token con `/api/access/login` |
| CORS bloqueado | Configurar origen permitido en `Startup.cs` |
| WebSocket no conecta | Verificar firewall, permitir puerto 7771 |

## 📄 Licencia

Este proyecto es parte del portafolio de desarrollo de dannyggg3.

## 👤 Autor

**dannyggg3**
- GitHub: [@dannyggg3](https://github.com/dannyggg3)

---

⭐ Si este proyecto te fue útil, considera darle una estrella
