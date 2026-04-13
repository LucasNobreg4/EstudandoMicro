# Compose modular por microservico

Estrutura:
- compose.infrastructure.yaml: RabbitMQ, Redis e bancos
- compose.catalog.yaml: Catalog.Api
- compose.orders.yaml: Orders.Api
- compose.payments.yaml: Payments.Api
- compose.notifications.yaml: Notifications.Worker

## Subir infraestrutura
```bash
docker compose -f compose/compose.infrastructure.yaml up -d
```

## Subir um micro especifico
```bash
docker compose -f compose/compose.infrastructure.yaml -f compose/compose.catalog.yaml up -d --build
```

## Subir varios micros
```bash
docker compose \
  -f compose/compose.infrastructure.yaml \
  -f compose/compose.catalog.yaml \
  -f compose/compose.orders.yaml \
  -f compose/compose.payments.yaml \
  -f compose/compose.notifications.yaml \
  up -d --build
```

## Derrubar stack modular
```bash
docker compose \
  -f compose/compose.infrastructure.yaml \
  -f compose/compose.catalog.yaml \
  -f compose/compose.orders.yaml \
  -f compose/compose.payments.yaml \
  -f compose/compose.notifications.yaml \
  down
```

Observacoes:
- Os arquivos de microservico devem ser usados junto com `compose.infrastructure.yaml`.
- Comunicacao entre containers e por nome de servico: `rabbitmq`, `redis`, `catalog-db`, `orders-db`, `payments-db`.
- Mensageria deve usar RabbitMQ com exchange topica e filas por consumidor.
