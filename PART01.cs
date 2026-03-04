/*
==========================
Part 01 – Theoretical
==========================

Q1: Relationship Types

a) University has Departments.
   → Composition
   Because if the University is destroyed, Departments no longer exist.

b) Driver uses a Car.
   → Association
   Driver does not own the car, just uses it.

c) Dog is an Animal.
   → Inheritance
   "is-a" relationship.

d) Team has Players.
   → Aggregation
   Players can exist even if the Team is deleted.

e) A method receives a Logger parameter and uses it.
   → Dependency
   The class depends on Logger temporarily.


============================================================

Q2: Access Modifiers & sealed

a) Protected field in parent class:
   - Yes, child class in different assembly can access it 
     ONLY if inheritance exists.
   - Cannot access it using object instance from outside.

b) protected internal:
   - Accessible within same assembly OR in derived classes.
   
   private protected:
   - Accessible only inside same assembly AND derived classes.

c) sealed keyword:
   - On class → prevents inheritance.
   - On method → prevents overriding in child classes.

d) Can we create object from sealed class?
   Yes.
   Sealed prevents inheritance, NOT object creation.
*/