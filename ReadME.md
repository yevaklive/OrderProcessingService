FROM THE ROOT FOLDER

Build & start all the containers:

`docker-compose up -d --build`

Stop the containers and remove volumes:

`docker-compose down -v`

After starting the containers, wait a few seconds (10-30) for the rabbitmq queue to start, while the webapi tries to connect to it.
I was trying to implement the healthchecks for the containers, but ran out of time.

Swagger Url is: 

`http://localhost:5000/swagger/index.html`

You have 2 endpoints to test, one to create order and one to get all the orders to verify the result:

`POST /api/Orders`
`GET /api/Orders`