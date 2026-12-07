// Exercise 9.2 – DOM family relations
var stories=document.getElementById("stories");
for(var i=0;i<stories.childNodes.length;i++) {
 var node=stories.childNodes[i];
 console.log("child "+i+" =",node," nodeType="+node.nodeType);
 if(node.nodeType===1) node.style.backgroundColor="#d9edf7";
}
console.log(document.getElementById("first").firstChild);
console.log(document.getElementById("first").firstChild.nextSibling);
console.log(document.getElementById("first").parentNode);
