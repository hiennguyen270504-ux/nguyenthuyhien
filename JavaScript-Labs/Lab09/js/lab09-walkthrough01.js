// Exercise 9.1 – Basic DOM selection
var msg = document.getElementById("msgArea");
msg.value = "here is some text";
document.getElementById("pageTitle").innerHTML = "Even newer title";
msg.value = document.getElementById("first").innerText;
msg.value = "My class is " + msg.getAttribute("class");
var elem = document.getElementsByTagName("textarea"); elem[0].value = "selected by tag name";
elem = document.getElementsByTagName("span");
for (var i=0;i<elem.length;i++) msg.value += "\n" + elem[i].innerText;
msg.value = ""; var counts=document.getElementsByClassName("count-number");
for (var j=0;j<counts.length;j++) msg.value += "\n"+counts[j].innerText;
var ps=document.querySelector("#first p"); msg.value=ps ? ps.innerHTML : "No paragraph found";
ps=document.querySelectorAll("#first p");
for(var k=0;k<ps.length;k++) msg.value += "\n"+ps[k].innerHTML;
msg.setAttribute("class","form-control");
document.getElementById("features").style.backgroundColor="green";
