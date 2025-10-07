FROM quay.io/keycloak/keycloak:26.1

# Copy the JDBC driver for SQL Server to the Keycloak providers directory
COPY ./drivers/mssql-jdbc-12.10.0.jre11.jar /opt/keycloak/providers/mssql-jdbc-12.10.0.jre11.jar

# Will be overridden inside Azure DevOps portal
ENV KC_BOOTSTRAP_ADMIN_USERNAME=admin
ENV KC_BOOTSTRAP_ADMIN_PASSWORD=admin
ENV KC_HOSTNAME=host.docker.internal
ENV KC_DB=mssql
ENV KC_DB_URL=jdbc:sqlserver://db:1433;databaseName=gamerhub-keycloak;encrypt=false;trustServerCertificate=false;
ENV KC_DB_USERNAME=sa
ENV KC_DB_PASSWORD=Password123!
#

# Set the default values for the environment variables
ENV KC_PROXY_HEADERS=xforwarded
ENV KC_HTTP_ENABLED=true
ENV KC_HOSTNAME_STRICT_HTTPS=false
ENV KC_HOSTNAME_STRICT=false
ENV KC_HEALTH_ENABLED=true

RUN /opt/keycloak/bin/kc.sh build

EXPOSE 8080

ENTRYPOINT ["/opt/keycloak/bin/kc.sh"]
CMD ["start", "--optimized"]

# To build the image, run the following command in the terminal:
# Before doing that, authenticate (az login) and (az acr login --name <acr-name>)
#1 docker build -t app-keycloak:v1 .
#2 docker tag app-keycloak:v1 <acr-name>.azurecr.io/app-keycloak:v1
#3 docker push <acr-name>.azurecr.io/app-keycloak:v1