### Core Components
- **Garage<T>** - Generic collection using internal array, implements IEnumerable
- **Vehicle** - Abstract base class with RegistrationNumber, Color, Wheels, Type
- **Vehicle Subclasses** - Airplane (engines), Motorcycle (cylinder volume), Car (fuel), Bus (seats), Boat (length)

### Business Logic
- **GarageHandler** - Facade between UI and garage operations
- **RegistrationValidator** - Static class ensuring global registration uniqueness

### User Interface
- **ConsoleUI** - Main coordinator
- **MenuDisplay** - Display helper methods
- **VehicleOperations** - CRUD operations
- **SearchOperations** - Search functionality
- **InputHelper** - Validated user input
