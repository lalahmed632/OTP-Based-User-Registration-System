const apiBaseUrl = "http://localhost:5073/api/auth";

document
    .getElementById("sendOtpBtn")
    .addEventListener("click", sendOtp);

document
    .getElementById("signupForm")
    .addEventListener("submit", verifyOtp);

async function sendOtp() {

    const fullName =
        document.getElementById("FullName").value;

    const email =
        document.getElementById("email").value;

    const password =
        document.getElementById("password").value;

    const confirmPassword =
        document.getElementById("confirmPassword").value;

    if (!fullName || !email || !password || !confirmPassword) {

        alert("Please fill all fields");

        return;
    }

    try {

        const response =
            await fetch(`${apiBaseUrl}/sendotp`, {

                method: "POST",

                headers: {
                    "Content-Type": "application/json"
                },

                body: JSON.stringify({

                    name: fullName,

                    email: email,

                    password: password,

                    confirmPassword: confirmPassword
                })
            });

        const result =
            await response.json().catch(() => null);

        if (!response.ok) {
            alert(result?.message || result || "Failed to send OTP");
            return;
        }

        alert(result?.message || "OTP generated");

    }
    catch (error) {

        console.error(error);

        alert("Cannot connect to backend");
    }
}

async function verifyOtp(event) {

    event.preventDefault();

    const email =
        document.getElementById("email").value;

    const otp =
        document.getElementById("otp").value;

    if (!otp) {

        alert("Enter OTP");

        return;
    }

    try {

        const response =
            await fetch(`${apiBaseUrl}/verifyotp`, {

                method: "POST",

                headers: {
                    "Content-Type": "application/json"
                },

                body: JSON.stringify({

                    email: email,

                    otp: otp
                })
            });

        const result =
            await response.json().catch(() => null);

        if (!response.ok) {
            alert(result?.message || result || "OTP verification failed");
            return;
        }

        alert(result?.message || "Registration completed");

    }
    catch (error) {

        console.error(error);

        alert("Cannot connect to backend");
    }
}
