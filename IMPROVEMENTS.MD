Improvements

* Added param checking and error handling flow for cleaner response to user
* Add comments and documentation
* Make selection of items to match with others an expression instead of fixed targetLength param
* Pre-instante more objects to that calculation is not slowed by reflection and object creation
* Possible DI to ease creation of service and configuration of injected objects
* Extra unit tests and an integration test for IO check
* Optimise the IGroupMatchStrategy search and instantiating to allow for dll's that implement the interfaces project
* Make LineResult into a struct per dataset type (byte,char,...) so struct only inits required data
* Make the execution recursive
* Cost & benefit of async vs sync in different scenario's
* Encoding options for files
