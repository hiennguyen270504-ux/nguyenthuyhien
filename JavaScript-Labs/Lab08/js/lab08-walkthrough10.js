// Exercise 8.10 – Creating JavaScript objects
function Order(product, price, quantity) {
  this.product = product; this.price = price; this.quantity = quantity;
  this.total = function () { return this.price * this.quantity; };
  this.output = function () {
    document.write('<section><h2>' + this.product + '</h2>Price: $' + this.price.toFixed(2) +
      '<br>Quantity: ' + this.quantity + '<br>Total: $' + this.total().toFixed(2) + '</section>');
  };
}
var example1 = new Order('Self Portrait in a Straw Hat',15,2);
var example2 = new Order('Untitled #23',10,4);
example1.output(); example2.output();
