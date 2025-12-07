# ML.NET Housing Price Predictor

This solution contains 2 projects:

1.  **PricePredictorTrainer** - trains an ML.NET regression model using the Boston Housing dataset (_Data_ folder) and exports a **model.zip** in the **Result** folder
2.  **PricePredictorApi** - ASP.NET Core Web API that loads the trained model and exposes an **/api/predict** endpoint for real-time price prediction.

---

## PricePredictorTrainer

-   Loads the Boston Housing dataset (_Data/boston.csv_)
-   Builds an ML.NET FastForest regression model
-   Trains on the dataset
-   Evaluates it (RMSE + R^2)
-   Saves the model to _Result/model.zip_

### Run training

```bash
cd PricePredictorTrainer
dotnet run
```

### Move trained model file

```bash
mv Result/model.zip ../PricePredictorApi/Model
```

---

## PricePredictorApi

-   Loads the **model.zip** file
-   Exposes a POST **/api/predict** endpoint

### Run API

```bash
cd PricePredictorApi
dotnet run
```

-   Swagger UI available at: http://localhost:5085/swagger

### Example request

```json
{
    "crim": 0.02,
    "zn": 12.5,
    "indus": 7.87,
    "chas": 0,
    "nox": 0.524,
    "rm": 6.3,
    "age": 45.2,
    "dis": 4.15,
    "rad": 4,
    "tax": 300,
    "ptratio": 19.1,
    "lstat": 9.7
}
```

### Example response

```json
{
    "predictedPrice": 28.46
}
```

---

## Future Improvements

-   Train using housing data for other locations

-   Add other trainers like LightGBM for even better accuracy

-   Support model retraining via API

-   Dockerization
