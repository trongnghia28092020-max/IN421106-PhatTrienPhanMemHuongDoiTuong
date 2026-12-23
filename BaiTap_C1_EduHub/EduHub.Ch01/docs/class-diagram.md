# Class Diagram - EduHub Domain Model

```mermaid
classDiagram
    class Member {
        +Guid Id [PK]
        +string Name
        +string Email
        +string StudentCode
        +DateTime JoinedAt
        +Create(name, email, studentCode) Member
        +IsActive() bool
    }

    class Club {
        +Guid Id [PK]
        +string Name
        +string Description
        +DateTime CreatedAt
        +List~Member~ Members
        +Create(name, description) Club
        +AddMember(member) void
        +MemberCount() int
    }

    class Event {
        +Guid Id [PK]
        +Guid ClubId [FK]
        +string Title
        +DateTime Date
        +int Capacity
        +bool IsOnline
        +Create(clubId, title, date, capacity, isOnline) Event
        +HasCapacity(registeredCount) bool
    }

    class Registration {
        +Guid Id [PK]
        +Guid MemberId [FK]
        +Guid EventId [FK]
        +DateTime RegisteredAt
        +string Status
        +Create(memberId, eventId) Registration
        +Confirm() void
        +Cancel() void
    }

    class CheckIn {
        +Guid Id [PK]
        +Guid RegistrationId [FK]
        +DateTime CheckedInAt
        +string Method
        +Create(registrationId, method) CheckIn
        +Summary() string
    }

    Club "1" --> "*" Event : organizes
    Club "*" o-- "*" Member : has
    Member "1" --> "*" Registration : makes
    Event "1" --> "*" Registration : receives
    Registration "1" --> "0..1" CheckIn : records
```