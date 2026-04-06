# Smart Car Rental System

Smart Car Rental System is a web application built with **ASP.NET Core MVC** and **Onion Architecture** for managing cars, locations, rentals, and returns.  
The system includes smart rental validation, automatic late return charges, and **weather-based vehicle recommendations** using the **Open-Meteo API**.

## Features

- Car management (create, edit, delete, details)
- Location management
- Car rental workflow
- Car return workflow
- Rental history for each user
- Validation to prevent overlapping rentals for the same car
- Automatic extra charge calculation for late returns
- Weather-based vehicle recommendations
- Suggested cars based on recommended vehicle category
- Card-based UI for displaying cars with images and details
- Friendly success and error messages with Bootstrap alerts

## Technologies Used

- **C#**
- **ASP.NET Core MVC**
- **Entity Framework Core**
- **SQL Server**
- **Bootstrap**
- **Open-Meteo Weather API**
- **Git / GitHub**

## Project Structure

The application follows **Onion Architecture** and is organized into layers:

- **Domain** – entities, enums, and DTOs
- **Repository** – data access logic
- **Service** – business logic and external API integration
- **Web** – controllers, views, and UI

## Main Functionalities

### Car and Location Management
Users can create, edit, view, and delete cars and locations.

### Rental Validation
The system prevents users from renting the same car for overlapping dates.

### Return Processing
When a car is returned, the system checks whether the return date is later than the agreed rental end date.  
If the return is late, an extra charge is calculated automatically based on the car's daily rental price.

### Weather-Based Recommendations
The application integrates the **Open-Meteo API** to provide weather-based recommendations for the selected pickup location and date.

Recommendation logic includes:
- **Clear weather** → Economy cars
- **Overcast / neutral conditions** → Standard cars
- **Rain / Snow / Thunderstorm** → SUV vehicles

Based on the recommended vehicle category, the system also displays suggested cars that match the category.

## Example Scenarios

- A user selects a car and rental dates.
- The system checks if the car is available for the selected period.
- The user can view the weather forecast for the pickup date.
- Based on the forecast, the system recommends a vehicle category.
- The system also shows additional cars that match the recommended category.
- If the car is returned late, the system automatically calculates an extra charge.

## Future improvements

- Filter suggested cars by both category and availability
- Filter suggested cars by location
- Add payment integration
- Add email notifications for rentals and returns
- Improve dashboard and analytics






