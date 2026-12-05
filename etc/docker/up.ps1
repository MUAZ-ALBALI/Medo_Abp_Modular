docker network create medo --label=medo
docker-compose -f containers/rabbitmq.yml up -d
docker-compose -f containers/redis.yml up -d
docker-compose -f containers/ollama.yml up -d
docker-compose -f containers/pgvector.yml up -d
docker-compose -f containers/qdrant.yml up -d
docker-compose -f containers/seq.yml up -d
exit $LASTEXITCODE
