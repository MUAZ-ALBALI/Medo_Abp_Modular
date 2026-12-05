docker-compose -f containers/rabbitmq.yml down
docker-compose -f containers/redis.yml down
docker-compose -f containers/ollama.yml down
docker-compose -f containers/pgvector.yml down
docker-compose -f containers/qdrant.yml down
docker-compose -f containers/seq.yml down
exit $LASTEXITCODE
