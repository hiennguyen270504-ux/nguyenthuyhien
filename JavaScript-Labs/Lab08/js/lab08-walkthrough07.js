var daysOfWeek = new Array(
    "Mon", "Tues", "Wed", "Thur", "Fri"
);

document.write(daysOfWeek + "<br>");
daysOfWeek.push("Sat");
document.write(daysOfWeek + "<br>");
daysOfWeek.unshift("Sun");
document.write(daysOfWeek + "<br>");

document.write("<table border='1'>");
document.write("<tr>");

for (var i = 0; i < daysOfWeek.length; i++) {
    document.write("<th>" + daysOfWeek[i] + "</th>");
}

document.write("</tr>");
document.write("</table>");

for (var i = 0; i < daysOfWeek.length; i++) {
    var day;

    if (daysOfWeek[i].length < 4) {
        day = daysOfWeek[i];
    } else {
        day = "<em>" + daysOfWeek[i] + "</em>";
    }

    document.write("<th>" + day + "</th>");
}

document.write("<table border='1'>");

document.write("<tr>");

for (var i = 0; i < daysOfWeek.length; i++) {
    document.write("<th>" + daysOfWeek[i] + "</th>");
}

document.write("</tr><tr>");

for (var day = 1; day <= 30; day++) {
    document.write("<td>" + day + "</td>");

    if (day % 7 === 0 && day !== 30) {
        document.write("</tr><tr>");
    }
}


document.write("</tr>");
document.write("</table>");