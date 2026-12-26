Feature: Calculator

Simple calculator for adding two numbers

@mytag
Scenario: Add two numbers
	Given The user is on the LoginPage
	When The user enters Username as "Admin" and Password as "admin123"
	And The user clicks on the Login button
	Then the user should be redirected to the Dashboard
	And The admin button is vosible 
	