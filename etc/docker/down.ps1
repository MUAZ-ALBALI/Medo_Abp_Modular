docker-compose -f containers/rabbitmq.yml down
docker-compose -f containers/redis.yml down
docker-compose -f containers/ollama.yml down
docker-compose -f containers/pgvector.yml down
docker-compose -f containers/qdrant.yml down
exit $LASTEXITCODE
