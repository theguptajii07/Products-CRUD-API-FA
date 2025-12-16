# Products-CRUD-API
[Http-GET]
curl --location 'http://localhost:5259/api/product'


[Http-POST]
curl --location 'http://localhost:5259/api/product' \
--header 'Content-Type: application/json' \
--data '
    {
        "Name" : "Beverley",
        "Description": "Water",
        "Price" : 150,
        "StockQuantity" : 3652,
        "isActive" : false
    }'


[HTTP-PUT]
curl --location --request PUT 'http://localhost:5259/api/product/3' \
--header 'Content-Type: application/json' \
--data '
    {
        "Id" : 3,
        "Name" : "Crompton",
        "Description": "Bulb",
        "Price" : 90,
        "StockQuantity" : 842,
        "isActive" : true
    }'


[Http-Delete]
curl --location --request DELETE 'http://localhost:5259/api/product/1'
