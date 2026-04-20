# 🏠 PropertyRentalSystem

## Llevar la aplicación a Azure

### Antes de empezar

instalar [Azure CLI](https://learn.microsoft.com/cli/azure/install-azure-cli), una vez instalado.
Inicia sesión:

```powershell
az login
```

Seleciona suscripciÓn de Azure:

```powershell
az account list --output table
az account set --subscription "<NOMBRE_O_ID_SUSCRIPCION>"
```

### Paso 1 — Definir los nombres de tus recursos

Ejecutar esto en la misma sesión de PowerShell que se usa durante todo el proceso:

```powershell
$RESOURCE_GROUP  = "rg-propertyrental"
$LOCATION        = "westeurope"            # Cambia la región si lo necesitas
$STORAGE_ACCOUNT = "stpropertyrental001"   # Solo minúsculas y números, máximo 24 caracteres, único en Azure
$APP_INSIGHTS    = "appi-propertyrental"
$FUNCTION_APP    = "func-propertyrental"   # Será parte de la URL, también tiene que ser único en Azure
```

### Paso 2 — Crear el grupo de recursos

```powershell
az group create `
  --name $RESOURCE_GROUP `
  --location $LOCATION
```

### Paso 3 — Crear la cuenta de Storage


```powershell
az storage account create `
  --name $STORAGE_ACCOUNT `
  --resource-group $RESOURCE_GROUP `
  --location $LOCATION `
  --sku Standard_LRS `
  --kind StorageV2
```

### Paso 4 — Crear Application Insights

```powershell
az monitor app-insights component create `
  --app $APP_INSIGHTS `
  --resource-group $RESOURCE_GROUP `
  --location $LOCATION `
  --kind web
```

Guardar cadena de conexión para usarla en el siguiente paso:

```powershell
$AI_CONNECTION_STRING = az monitor app-insights component show `
  --app $APP_INSIGHTS `
  --resource-group $RESOURCE_GROUP `
  --query connectionString `
  --output tsv
```

### Paso 5 — Crear la Function App

Aquí es donde vive nuestra aplicación en Azure. Usamos el **plan de consumo**:

```powershell
az functionapp create `
  --name $FUNCTION_APP `
  --resource-group $RESOURCE_GROUP `
  --storage-account $STORAGE_ACCOUNT `
  --consumption-plan-location $LOCATION `
  --runtime dotnet-isolated `
  --runtime-version 8 `
  --functions-version 4 `
  --os-type Windows
```

### Paso 6 — Configurar las variables de entorno en Azure

```powershell
az functionapp config appsettings set `
  --name $FUNCTION_APP `
  --resource-group $RESOURCE_GROUP `
  --settings `
    "FUNCTIONS_WORKER_RUNTIME=dotnet-isolated" `
    "APPLICATIONINSIGHTS_CONNECTION_STRING=$AI_CONNECTION_STRING"
```

### Paso 7 — Desplegar el código

1. Haz clic derecho sobre `PropertyRentalSystem.Api` → **Publicar**
2. Selecciona **Azure** → **Azure Function App (Windows)**
3. Inicia sesión con tu cuenta y elige la Function App del paso 5
4. Pulsa **Publicar** y espera

### Paso 8 — Comprobar que todo funciona

```powershell
# Mira las funciones que se han registrado
az functionapp function list `
  --name $FUNCTION_APP `
  --resource-group $RESOURCE_GROUP `
  --output table

# Haz una petición real a la API ya en Azure
curl "https://$FUNCTION_APP.azurewebsites.net/api/properties"
```

---
