import WalletConnect from "@walletconnect/client";
import QRCodeModal from "@walletconnect/qrcode-modal";
import Web3 from "web3";

let connector = new WalletConnect({
    bridge: "https://bridge.walletconnect.org"
});

async function conectarBilletera() {
    if (!connector.connected) {
        await connector.createSession();
        QRCodeModal.open(connector.uri, () => {
            console.log("QR Code Modal closed");
        });
    }

    connector.on("connect", (error, payload) => {
        if (error) {
            console.error(error);
            return;
        }
        QRCodeModal.close();
        const { accounts } = payload.params[0];
        console.log("Wallet conectada:", accounts[0]);
        sendAddressToUnity(accounts[0]);
    });
}

function sendAddressToUnity(address) {
    if (typeof window.unityInstance !== "undefined") {
        window.unityInstance.SendMessage("MenuInicial", "RecibirDireccionWallet", address);
    }
}
