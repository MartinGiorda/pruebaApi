# Veterinaria API

Backend REST para administrar animales atendidos en una veterinaria, sus dueños y el historial de atenciones.

## Recursos identificados

- **Dueños (`owners`)**: DNI, nombre y apellido.
- **Animales (`animals`)**: especie, nombre, raza, edad, sexo y dueño opcional.
- **Atenciones (`attentions`)**: motivo de consulta, tratamiento, medicamentos y fecha de atención asociada a un animal.

## Reglas principales

- Un animal puede no tener dueño.
- El DNI de un dueño no puede repetirse.
- Las atenciones se registran para un animal existente.
- La fecha de atención no puede ser futura ni tener más de 30 días de antigüedad respecto del día en que se registra.

## Endpoints REST

### Dueños

| Acción | Método y URL | Parámetros URL | Cuerpo request | Respuesta exitosa | Estados posibles |
| --- | --- | --- | --- | --- | --- |
| Listar dueños | `GET /api/owners` | Ninguno | Ninguno | Lista de dueños | `200` |
| Obtener dueño | `GET /api/owners/{id}` | `id`: identificador del dueño | Ninguno | Dueño encontrado | `200`, `404` |
| Crear dueño | `POST /api/owners` | Ninguno | `dni`, `firstName`, `lastName` | Dueño creado | `201`, `400`, `409` |
| Actualizar dueño | `PUT /api/owners/{id}` | `id`: identificador del dueño | `dni`, `firstName`, `lastName` | Dueño actualizado | `200`, `400`, `404`, `409` |
| Eliminar dueño | `DELETE /api/owners/{id}` | `id`: identificador del dueño | Ninguno | Sin cuerpo | `204`, `404` |

### Animales

| Acción | Método y URL | Parámetros URL | Cuerpo request | Respuesta exitosa | Estados posibles |
| --- | --- | --- | --- | --- | --- |
| Listar animales | `GET /api/animals` | Ninguno | Ninguno | Lista de animales con dueño opcional | `200` |
| Obtener animal | `GET /api/animals/{id}` | `id`: identificador del animal | Ninguno | Animal encontrado con dueño opcional | `200`, `404` |
| Crear animal | `POST /api/animals` | Ninguno | `species`, `name`, `breed`, `age`, `sex`, `ownerId` opcional | Animal creado | `201`, `400` |
| Actualizar animal | `PUT /api/animals/{id}` | `id`: identificador del animal | `species`, `name`, `breed`, `age`, `sex`, `ownerId` opcional | Animal actualizado | `200`, `400`, `404` |
| Eliminar animal | `DELETE /api/animals/{id}` | `id`: identificador del animal | Ninguno | Sin cuerpo | `204`, `404` |

### Atenciones

| Acción | Método y URL | Parámetros URL | Cuerpo request | Respuesta exitosa | Estados posibles |
| --- | --- | --- | --- | --- | --- |
| Listar atenciones de un animal | `GET /api/animals/{animalId}/attentions` | `animalId`: identificador del animal | Ninguno | Lista de atenciones del animal | `200`, `404` |
| Obtener atención | `GET /api/animals/{animalId}/attentions/{id}` | `animalId`: identificador del animal, `id`: identificador de atención | Ninguno | Atención encontrada | `200`, `404` |
| Crear atención | `POST /api/animals/{animalId}/attentions` | `animalId`: identificador del animal | `consultationReason`, `treatment`, `medications` opcional, `attentionDate` | Atención creada | `201`, `400`, `404` |
| Actualizar atención | `PUT /api/animals/{animalId}/attentions/{id}` | `animalId`: identificador del animal, `id`: identificador de atención | `consultationReason`, `treatment`, `medications` opcional, `attentionDate` | Atención actualizada | `200`, `400`, `404` |
| Eliminar atención | `DELETE /api/animals/{animalId}/attentions/{id}` | `animalId`: identificador del animal, `id`: identificador de atención | Ninguno | Sin cuerpo | `204`, `404` |

## Ejemplos de cuerpos JSON

### Crear dueño

```json
{
  "dni": "12345678",
  "firstName": "Ana",
  "lastName": "García"
}
```

### Crear animal

```json
{
  "species": "Perro",
  "name": "Firulais",
  "breed": "Mestizo",
  "age": 4,
  "sex": "Macho",
  "ownerId": 1
}
```

### Crear atención

```json
{
  "consultationReason": "Control general",
  "treatment": "Revisión clínica completa",
  "medications": "Antiparasitario",
  "attentionDate": "2026-05-28"
}
```
